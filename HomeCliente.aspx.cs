using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class HomeCliente : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CarregarProdutosDestaque();
            CarregarGiftCardsDestaque();
        }
    }

    private void CarregarProdutosDestaque()
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = @"
                SELECT TOP 6 
                    P.IdProduto, 
                    P.NomeProduto, 
                    P.Preco, 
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
                WHERE P.TipoProduto = 'Jogo' AND P.Estoque > 0 AND P.Ativo = 1
                ORDER BY NEWID()";

            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();

            adapter.Fill(dt);

            // Vincular os dados ao Repeater
            rptProdutosDestaque.DataSource = dt;
            rptProdutosDestaque.DataBind();
        }
    }

    private void CarregarGiftCardsDestaque()
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = @"
                SELECT TOP 3 
                    P.IdProduto, 
                    P.NomeProduto, 
                    P.Preco, 
                    PL.NomePlataforma
                FROM Produtos P
                INNER JOIN Plataformas PL ON P.IdPlataforma = PL.IdPlataforma
                WHERE P.TipoProduto = 'GiftCard' AND P.Estoque > 0 AND P.Ativo = 1
                ORDER BY NEWID()";

            SqlCommand command = new SqlCommand(query, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();

            adapter.Fill(dt);

            // Vincular os dados ao Repeater
            rptGiftCardsDestaque.DataSource = dt;
            rptGiftCardsDestaque.DataBind();
        }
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
            Response.Redirect("Login.aspx?returnUrl=HomeCliente.aspx");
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