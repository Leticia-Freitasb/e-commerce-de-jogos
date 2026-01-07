using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;
using System.Activities.Expressions;

public partial class HomeClienteProdutos : System.Web.UI.Page
{
    private int paginaAtual = 1;
    private const int produtosPorPagina = 9;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["pagina"] != null)
            {
                int.TryParse(Request.QueryString["pagina"], out paginaAtual);
            }

            CarregarProdutos();
        }
    }

    private void CarregarProdutos()
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            // Query base com todos os JOINS necessários
            string query = @"
                SELECT 
                    P.IdProduto, 
                    P.NomeProduto, 
                    P.Preco, 
                    P.TipoProduto,
                    PL.NomePlataforma,
                    D.NomeDesenvolvedor,
                    PB.NomePublicadora,
                    C.NomeClassificacao,
                    (SELECT STRING_AGG(G.NomeGenero, ', ') 
                     FROM ProdutoGeneros PG 
                     INNER JOIN Generos G ON PG.IdGenero = G.IdGenero 
                     WHERE PG.IdProduto = P.IdProduto) AS Generos
                FROM Produtos P
                INNER JOIN Plataformas PL ON P.IdPlataforma = PL.IdPlataforma
                LEFT JOIN Desenvolvedores D ON P.IdDesenvolvedor = D.IdDesenvolvedor
                LEFT JOIN Publicadoras PB ON P.IdPublicadora = PB.IdPublicadora
                LEFT JOIN Classificacoes C ON P.IdClassificacao = C.IdClassificacao
                WHERE P.Estoque > 0 AND P.Ativo = 1";

            List<SqlParameter> parameters = new List<SqlParameter>();
            List<string> whereConditions = new List<string>();
            List<string> filtrosAtivos = new List<string>();

            // Aplica filtro de pesquisa (DEVE SER O PRIMEIRO)
            AplicarFiltroPesquisa(parameters, whereConditions, filtrosAtivos);

            // Aplica os outros filtros
            AplicarFiltroGeneros(parameters, whereConditions, filtrosAtivos);
            AplicarFiltroDesenvolvedores(parameters, whereConditions, filtrosAtivos);
            AplicarFiltroPublicadoras(parameters, whereConditions, filtrosAtivos);
            AplicarFiltroClassificacoes(parameters, whereConditions, filtrosAtivos);
            AplicarFiltroPlataformas(parameters, whereConditions, filtrosAtivos);
            AplicarFiltroGrupoPlataforma(parameters, whereConditions, filtrosAtivos);
            AplicarFiltroTipo(parameters, whereConditions, filtrosAtivos);

            // Adiciona condições WHERE se houver filtros
            if (whereConditions.Count > 0)
            {
                query += " AND " + string.Join(" AND ", whereConditions);
            }

            query += " ORDER BY P.NomeProduto";

            // CORREÇÃO: Query de contagem com os mesmos JOINS
            string countQuery = @"
                SELECT COUNT(*)
                FROM Produtos P
                INNER JOIN Plataformas PL ON P.IdPlataforma = PL.IdPlataforma
                LEFT JOIN Desenvolvedores D ON P.IdDesenvolvedor = D.IdDesenvolvedor
                LEFT JOIN Publicadoras PB ON P.IdPublicadora = PB.IdPublicadora
                LEFT JOIN Classificacoes C ON P.IdClassificacao = C.IdClassificacao
                WHERE P.Estoque > 0";

            if (whereConditions.Count > 0)
            {
                countQuery += " AND " + string.Join(" AND ", whereConditions);
            }

            SqlCommand countCommand = new SqlCommand(countQuery, connection);
            foreach (var param in parameters)
            {
                // Remove o @ dos nomes dos parâmetros para a query de contagem
                string paramName = param.ParameterName.StartsWith("@") ? param.ParameterName.Substring(1) : param.ParameterName;
                countCommand.Parameters.AddWithValue("@" + paramName, param.Value);
            }

            connection.Open();
            int totalProdutos = (int)countCommand.ExecuteScalar();
            connection.Close();

            litTotalProdutos.Text = totalProdutos.ToString();

            // Adiciona paginação
            query += " OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
            parameters.Add(new SqlParameter("@Offset", (paginaAtual - 1) * produtosPorPagina));
            parameters.Add(new SqlParameter("@PageSize", produtosPorPagina));

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parameters.ToArray());

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();

            connection.Open();
            adapter.Fill(dt);
            connection.Close();

            // Configura repeater e paginação
            rptProdutos.DataSource = dt;
            rptProdutos.DataBind();

            ConfigurarPaginacao(totalProdutos);
            ConfigurarFiltrosAtivos(filtrosAtivos);
            ConfigurarTituloPesquisa(filtrosAtivos);
        }
    }

    // MÉTODO DE PESQUISA - Busca em múltiplos campos
    private void AplicarFiltroPesquisa(List<SqlParameter> parameters, List<string> whereConditions, List<string> filtrosAtivos)
    {
        if (Request.QueryString["pesquisa"] != null)
        {
            string termoPesquisa = Request.QueryString["pesquisa"].Trim();
            if (!string.IsNullOrEmpty(termoPesquisa))
            {
                // Pesquisa em nome do produto, plataforma, desenvolvedor, publicadora, classificacao e generos
                string condicaoPesquisa = @"
                (P.NomeProduto LIKE '%' + @TermoPesquisa + '%' 
                 OR PL.NomePlataforma LIKE '%' + @TermoPesquisa + '%' 
                 OR D.NomeDesenvolvedor LIKE '%' + @TermoPesquisa + '%' 
                 OR PB.NomePublicadora LIKE '%' + @TermoPesquisa + '%'
                 OR C.NomeClassificacao LIKE '%' + @TermoPesquisa + '%'
                 OR EXISTS (SELECT 1 FROM ProdutoGeneros PG 
                           INNER JOIN Generos G ON PG.IdGenero = G.IdGenero 
                           WHERE PG.IdProduto = P.IdProduto 
                           AND G.NomeGenero LIKE '%' + @TermoPesquisa + '%'))
                AND P.Ativo = 1";


                whereConditions.Add(condicaoPesquisa);
                parameters.Add(new SqlParameter("@TermoPesquisa", termoPesquisa));

                filtrosAtivos.Add($"Pesquisa: \"{termoPesquisa}\"");
            }
        }
    }

    // MÉTODO EXISTENTE: AplicarFiltroGeneros
    private void AplicarFiltroGeneros(List<SqlParameter> parameters, List<string> whereConditions, List<string> filtrosAtivos)
    {
        if (Request.QueryString["generos"] != null)
        {
            string[] generos = Request.QueryString["generos"].Split(',');
            if (generos.Length > 0)
            {
                string subQuery = @"EXISTS (SELECT 1 FROM ProdutoGeneros PG 
                                          WHERE PG.IdProduto = P.IdProduto 
                                          AND PG.IdGenero IN ({0}))";

                string placeholders = string.Join(",", generos.Select((v, i) => "@genero" + i));
                whereConditions.Add(string.Format(subQuery, placeholders));

                for (int i = 0; i < generos.Length; i++)
                {
                    parameters.Add(new SqlParameter("@genero" + i, generos[i]));
                }

                filtrosAtivos.Add("Gêneros: " + ObterNomesPorIds("Generos", "NomeGenero", "IdGenero", generos));
            }
        }
    }

    // MÉTODO EXISTENTE: AplicarFiltroDesenvolvedores
    private void AplicarFiltroDesenvolvedores(List<SqlParameter> parameters, List<string> whereConditions, List<string> filtrosAtivos)
    {
        if (Request.QueryString["desenvolvedores"] != null)
        {
            string[] desenvolvedores = Request.QueryString["desenvolvedores"].Split(',');
            if (desenvolvedores.Length > 0)
            {
                string placeholders = string.Join(",", desenvolvedores.Select((v, i) => "@dev" + i));
                whereConditions.Add($"P.IdDesenvolvedor IN ({placeholders})");

                for (int i = 0; i < desenvolvedores.Length; i++)
                {
                    parameters.Add(new SqlParameter("@dev" + i, desenvolvedores[i]));
                }

                filtrosAtivos.Add("Desenvolvedores: " + ObterNomesPorIds("Desenvolvedores", "NomeDesenvolvedor", "IdDesenvolvedor", desenvolvedores));
            }
        }
    }

    // MÉTODO EXISTENTE: AplicarFiltroPublicadoras
    private void AplicarFiltroPublicadoras(List<SqlParameter> parameters, List<string> whereConditions, List<string> filtrosAtivos)
    {
        if (Request.QueryString["publicadoras"] != null)
        {
            string[] publicadoras = Request.QueryString["publicadoras"].Split(',');
            if (publicadoras.Length > 0)
            {
                string placeholders = string.Join(",", publicadoras.Select((v, i) => "@pub" + i));
                whereConditions.Add($"P.IdPublicadora IN ({placeholders})");

                for (int i = 0; i < publicadoras.Length; i++)
                {
                    parameters.Add(new SqlParameter("@pub" + i, publicadoras[i]));
                }

                filtrosAtivos.Add("Publicadoras: " + ObterNomesPorIds("Publicadoras", "NomePublicadora", "IdPublicadora", publicadoras));
            }
        }
    }

    // MÉTODO EXISTENTE: AplicarFiltroClassificacoes
    private void AplicarFiltroClassificacoes(List<SqlParameter> parameters, List<string> whereConditions, List<string> filtrosAtivos)
    {
        if (Request.QueryString["classificacoes"] != null)
        {
            string[] classificacoes = Request.QueryString["classificacoes"].Split(',');
            if (classificacoes.Length > 0)
            {
                string placeholders = string.Join(",", classificacoes.Select((v, i) => "@class" + i));
                whereConditions.Add($"P.IdClassificacao IN ({placeholders})");

                for (int i = 0; i < classificacoes.Length; i++)
                {
                    parameters.Add(new SqlParameter("@class" + i, classificacoes[i]));
                }

                filtrosAtivos.Add("Classificações: " + ObterNomesPorIds("Classificacoes", "NomeClassificacao", "IdClassificacao", classificacoes));
            }
        }
    }

    // MÉTODO EXISTENTE: AplicarFiltroPlataformas
    private void AplicarFiltroPlataformas(List<SqlParameter> parameters, List<string> whereConditions, List<string> filtrosAtivos)
    {
        if (Request.QueryString["plataformas"] != null)
        {
            string[] plataformas = Request.QueryString["plataformas"].Split(',');
            if (plataformas.Length > 0)
            {
                string placeholders = string.Join(",", plataformas.Select((v, i) => "@plat" + i));
                whereConditions.Add($"P.IdPlataforma IN ({placeholders})");

                for (int i = 0; i < plataformas.Length; i++)
                {
                    parameters.Add(new SqlParameter("@plat" + i, plataformas[i]));
                }

                filtrosAtivos.Add("Plataformas: " + ObterNomesPorIds("Plataformas", "NomePlataforma", "IdPlataforma", plataformas));
            }
        }
    }

    // MÉTODO EXISTENTE: AplicarFiltroGrupoPlataforma
    private void AplicarFiltroGrupoPlataforma(List<SqlParameter> parameters, List<string> whereConditions, List<string> filtrosAtivos)
    {
        if (Request.QueryString["plataformaGrupo"] != null)
        {
            string grupo = Request.QueryString["plataformaGrupo"].ToLower();
            List<int> idsPlataforma = new List<int>();
            string nomeGrupo = "";

            switch (grupo)
            {
                case "pc":
                    idsPlataforma = ObterIdsPlataformaPorNome(new[] { "PC", "Windows" });
                    nomeGrupo = "PC";
                    break;
                case "playstation":
                    idsPlataforma = ObterIdsPlataformaPorNome(new[] { "PlayStation", "PS4", "PS5", "Playstation" });
                    nomeGrupo = "PlayStation";
                    break;
                case "xbox":
                    idsPlataforma = ObterIdsPlataformaPorNome(new[] { "Xbox", "Xbox One", "Xbox Series" });
                    nomeGrupo = "Xbox";
                    break;
                case "nintendo":
                    idsPlataforma = ObterIdsPlataformaPorNome(new[] { "Nintendo", "Switch" });
                    nomeGrupo = "Nintendo";
                    break;
            }

            if (idsPlataforma.Count > 0)
            {
                string placeholders = string.Join(",", idsPlataforma.Select((id, i) => "@plataformaGrupo" + i));
                whereConditions.Add($"P.IdPlataforma IN ({placeholders})");

                for (int i = 0; i < idsPlataforma.Count; i++)
                {
                    parameters.Add(new SqlParameter("@plataformaGrupo" + i, idsPlataforma[i]));
                }

                filtrosAtivos.Add($"Plataforma: {nomeGrupo}");
            }
        }
    }

    // MÉTODO EXISTENTE: AplicarFiltroTipo
    private void AplicarFiltroTipo(List<SqlParameter> parameters, List<string> whereConditions, List<string> filtrosAtivos)
    {
        if (Request.QueryString["tipo"] != null)
        {
            string tipo = Request.QueryString["tipo"];
            whereConditions.Add("P.TipoProduto = @TipoProduto");
            parameters.Add(new SqlParameter("@TipoProduto", tipo));
            filtrosAtivos.Add($"Tipo: {tipo}");
        }
    }

    // MÉTODO EXISTENTE: ObterIdsPlataformaPorNome
    private List<int> ObterIdsPlataformaPorNome(string[] nomes)
    {
        List<int> ids = new List<int>();
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "SELECT IdPlataforma FROM Plataformas WHERE ";
            List<string> conditions = new List<string>();

            foreach (string nome in nomes)
            {
                conditions.Add($"NomePlataforma LIKE '%{nome}%'");
            }

            query += string.Join(" OR ", conditions);

            SqlCommand command = new SqlCommand(query, connection);
            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ids.Add(Convert.ToInt32(reader["IdPlataforma"]));
            }

            reader.Close();
        }

        return ids;
    }

    // MÉTODO EXISTENTE: ObterNomesPorIds
    private string ObterNomesPorIds(string tabela, string campoNome, string campoId, string[] ids)
    {
        if (ids.Length == 0) return string.Empty;

        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
        string placeholders = string.Join(",", ids.Select((v, i) => "@id" + i));
        string query = $"SELECT {campoNome} FROM {tabela} WHERE {campoId} IN ({placeholders})";

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            for (int i = 0; i < ids.Length; i++)
            {
                command.Parameters.AddWithValue("@id" + i, ids[i]);
            }

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            List<string> nomes = new List<string>();

            while (reader.Read())
            {
                nomes.Add(reader[campoNome].ToString());
            }

            reader.Close();
            return string.Join(", ", nomes);
        }
    }

    // MÉTODO EXISTENTE: ConfigurarPaginacao
    private void ConfigurarPaginacao(int totalProdutos)
    {
        int totalPaginas = (int)Math.Ceiling((double)totalProdutos / produtosPorPagina);

        if (totalPaginas > 1)
        {
            divPaginacao.Visible = true;
            litPaginaAtual.Text = $"{paginaAtual} de {totalPaginas}";

            btnAnterior.Enabled = (paginaAtual > 1);
            btnProximo.Enabled = (paginaAtual < totalPaginas);
        }
        else
        {
            divPaginacao.Visible = false;
        }
    }

    // MÉTODO EXISTENTE: ConfigurarFiltrosAtivos
    private void ConfigurarFiltrosAtivos(List<string> filtrosAtivos)
    {
        if (filtrosAtivos.Count > 0)
        {
            divFiltrosAtivos.Visible = true;
            litFiltrosAtivos.Text = string.Empty;

            foreach (string filtro in filtrosAtivos)
            {
                litFiltrosAtivos.Text += $"<span class='filtro-tag'>{filtro}</span> ";
            }
        }
        else
        {
            divFiltrosAtivos.Visible = false;
        }
    }

    // NOVO MÉTODO: Configurar título baseado na pesquisa
    private void ConfigurarTituloPesquisa(List<string> filtrosAtivos)
    {
        if (Request.QueryString["pesquisa"] != null)
        {
            string termoPesquisa = Request.QueryString["pesquisa"];
            litTitulo.Text = $"Resultados para: \"{termoPesquisa}\"";
        }
        else if (filtrosAtivos.Count > 0)
        {
            litTitulo.Text = "Produtos Filtrados";
        }
        else
        {
            litTitulo.Text = "Todos os Produtos";
        }
    }

    // MÉTODOS EXISTENTES: Paginação
    protected void btnAnterior_Click(object sender, EventArgs e)
    {
        paginaAtual--;
        RedirecionarComFiltros();
    }

    protected void btnProximo_Click(object sender, EventArgs e)
    {
        paginaAtual++;
        RedirecionarComFiltros();
    }

    protected void btnLimparTodosFiltros_Click(object sender, EventArgs e)
    {
        Response.Redirect("HomeClienteProdutos.aspx");
    }

    private void RedirecionarComFiltros()
    {
        string url = "HomeClienteProdutos.aspx?pagina=" + paginaAtual;

        // Mantém os filtros atuais
        string[] parametrosFiltro = { "pesquisa", "generos", "desenvolvedores", "publicadoras", "classificacoes", "plataformas", "plataformaGrupo", "tipo" };
        foreach (string param in parametrosFiltro)
        {
            if (Request.QueryString[param] != null)
            {
                url += "&" + param + "=" + Server.UrlEncode(Request.QueryString[param]);
            }
        }

        Response.Redirect(url);
    }

    // Método para formatar o preço
    public string FormatarPreco(object preco)
    {
        if (preco == null || preco == DBNull.Value) return "R$ 0,00";

        decimal valor;
        if (decimal.TryParse(preco.ToString(), out valor))
        {
            return string.Format("R$ {0:N2}", valor);
        }

        return "R$ 0,00";
    }

    // Método para obter a URL da imagem do produto
    public string ObterUrlImagem(object idProduto, object nomeProduto)
    {
        if (idProduto == null || nomeProduto == null)
            return "https://via.placeholder.com/300x200.png?text=Produto";

        string caminhoVirtual = $"~/Imagens/Produtos/{idProduto}.jpg";
        string caminhoFisico = Server.MapPath(caminhoVirtual);

        // Se existir a imagem, usa ela. Caso contrário, mostra o placeholder.
        if (System.IO.File.Exists(caminhoFisico))
            return ResolveUrl(caminhoVirtual);
        else
            return $"https://via.placeholder.com/300x200.png?text={Server.UrlEncode(nomeProduto.ToString())}";
    }

    // Método para o evento de compra
    protected void btnComprar_Command(object sender, CommandEventArgs e)
    {
        if (Session["IdUsuario"] == null)
        {
            Response.Redirect("Login.aspx?returnUrl=HomeClienteProdutos.aspx");
            return;
        }

        string idProduto = e.CommandArgument.ToString();
        AdicionarAoCarrinho(idProduto);
        Response.Redirect("Carrinho.aspx");
    }

    private void AdicionarAoCarrinho(string idProduto)
    {
        // Verificar se o carrinho já existe na sessão
        DataTable carrinho;
        if (Session["Carrinho"] == null)
        {
            carrinho = new DataTable();
            carrinho.Columns.Add("IdProduto", typeof(int));
            carrinho.Columns.Add("NomeProduto", typeof(string));
            carrinho.Columns.Add("Preco", typeof(decimal));
            carrinho.Columns.Add("Quantidade", typeof(int));
            carrinho.Columns.Add("Plataforma", typeof(string));
        }
        else
        {
            carrinho = (DataTable)Session["Carrinho"];
        }

        // Buscar informações do produto
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = @"
            SELECT P.IdProduto, P.NomeProduto, P.Preco, PL.NomePlataforma
            FROM Produtos P
            INNER JOIN Plataformas PL ON P.IdPlataforma = PL.IdPlataforma
            WHERE P.IdProduto = @IdProduto";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@IdProduto", idProduto);

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                // Verificar se o produto já está no carrinho
                DataRow[] existingRows = carrinho.Select($"IdProduto = {idProduto}");

                if (existingRows.Length > 0)
                {
                    // Se já existe, aumentar a quantidade
                    existingRows[0]["Quantidade"] = (int)existingRows[0]["Quantidade"] + 1;
                }
                else
                {
                    // Se não existe, adicionar novo item
                    DataRow newRow = carrinho.NewRow();
                    newRow["IdProduto"] = reader["IdProduto"];
                    newRow["NomeProduto"] = reader["NomeProduto"];
                    newRow["Preco"] = reader["Preco"];
                    newRow["Quantidade"] = 1;
                    newRow["Plataforma"] = reader["NomePlataforma"];
                    carrinho.Rows.Add(newRow);
                }

                Session["Carrinho"] = carrinho;
            }

            reader.Close();
        }
    }
}