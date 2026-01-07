using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Vendas : System.Web.UI.Page
{
    private int paginaAtual = 1;
    private const int vendasPorPagina = 10;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Definir datas padrão (últimos 30 dias)
            txtDataInicio.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
            txtDataFim.Text = DateTime.Now.ToString("yyyy-MM-dd");

            CarregarVendas();
            CarregarResumo();
        }
    }

    private void CarregarVendas()
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            // Query principal para obter as vendas
            string query = @"
                SELECT 
                    V.IdVenda,
                    V.DataVenda,
                    U.Nome AS NomeCliente,
                    U.Email AS EmailCliente,
                    (SELECT COUNT(*) FROM VendaItens VI WHERE VI.IdVenda = V.IdVenda) AS TotalItens,
                    (SELECT SUM(VI.Quantidade * VI.PrecoUnitario) FROM VendaItens VI WHERE VI.IdVenda = V.IdVenda) AS TotalVenda
                FROM Vendas V
                INNER JOIN Usuarios U ON V.IdUsuario = U.IdUsuario
                WHERE 1=1";

            // Adicionar filtros
            if (!string.IsNullOrEmpty(txtDataInicio.Text))
            {
                query += " AND V.DataVenda >= @DataInicio";
            }
            if (!string.IsNullOrEmpty(txtDataFim.Text))
            {
                query += " AND V.DataVenda <= @DataFim";
            }
            if (!string.IsNullOrEmpty(txtCliente.Text))
            {
                query += " AND U.Nome LIKE '%' + @Cliente + '%'";
            }

            query += " ORDER BY V.DataVenda DESC";

            // Query para contar o total de registros
            string countQuery = query.Replace("SELECT V.IdVenda, V.DataVenda, U.Nome AS NomeCliente, U.Email AS EmailCliente, (SELECT COUNT(*) FROM VendaItens VI WHERE VI.IdVenda = V.IdVenda) AS TotalItens, (SELECT SUM(VI.Quantidade * VI.PrecoUnitario) FROM VendaItens VI WHERE VI.IdVenda = V.IdVenda) AS TotalVenda",
                                             "SELECT COUNT(*)");

            SqlCommand countCommand = new SqlCommand(countQuery, connection);
            AplicarFiltros(countCommand);

            connection.Open();
            int totalVendas = (int)countCommand.ExecuteScalar();
            connection.Close();

            // Adicionar paginação
            query += " OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            SqlCommand command = new SqlCommand(query, connection);
            AplicarFiltros(command);
            command.Parameters.AddWithValue("@Offset", (paginaAtual - 1) * vendasPorPagina);
            command.Parameters.AddWithValue("@PageSize", vendasPorPagina);

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();

            connection.Open();
            adapter.Fill(dt);
            connection.Close();

            // Configurar repeater
            if (dt.Rows.Count > 0)
            {
                pnlNenhumaVenda.Visible = false;
                rptVendas.DataSource = dt;
                rptVendas.DataBind();
            }
            else
            {
                pnlNenhumaVenda.Visible = true;
            }

            // Configurar paginação
            ConfigurarPaginacao(totalVendas);
        }
    }

    private void CarregarResumo()
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = @"
                SELECT 
                    COUNT(*) AS TotalVendas,
                    ISNULL(SUM(VI.Quantidade * VI.PrecoUnitario), 0) AS ValorTotal,
                    ISNULL(SUM(VI.Quantidade), 0) AS TotalProdutos
                FROM Vendas V
                INNER JOIN VendaItens VI ON V.IdVenda = VI.IdVenda
                INNER JOIN Usuarios U ON V.IdUsuario = U.IdUsuario
                WHERE 1=1";

            // Adicionar filtros
            if (!string.IsNullOrEmpty(txtDataInicio.Text))
            {
                query += " AND V.DataVenda >= @DataInicio";
            }
            if (!string.IsNullOrEmpty(txtDataFim.Text))
            {
                query += " AND V.DataVenda <= @DataFim";
            }
            if (!string.IsNullOrEmpty(txtCliente.Text))
            {
                query += " AND U.Nome LIKE '%' + @Cliente + '%'";
            }

            SqlCommand command = new SqlCommand(query, connection);
            AplicarFiltros(command);

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                int totalVendas = reader.GetInt32(0);
                decimal valorTotal = reader.GetDecimal(1);
                int totalProdutos = reader.GetInt32(2);
                decimal ticketMedio = totalVendas > 0 ? valorTotal / totalVendas : 0;

                litTotalVendas.Text = totalVendas.ToString();
                litValorTotal.Text = FormatCurrency(valorTotal);
                litTotalProdutos.Text = totalProdutos.ToString();
                litTicketMedio.Text = FormatCurrency(ticketMedio);
            }

            reader.Close();
        }
    }

    private void AplicarFiltros(SqlCommand command)
    {
        if (!string.IsNullOrEmpty(txtDataInicio.Text))
        {
            command.Parameters.AddWithValue("@DataInicio", DateTime.Parse(txtDataInicio.Text));
        }
        if (!string.IsNullOrEmpty(txtDataFim.Text))
        {
            command.Parameters.AddWithValue("@DataFim", DateTime.Parse(txtDataFim.Text).AddDays(1).AddSeconds(-1));
        }
        if (!string.IsNullOrEmpty(txtCliente.Text))
        {
            command.Parameters.AddWithValue("@Cliente", txtCliente.Text.Trim());
        }
    }

    protected void rptVendas_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataRowView row = (DataRowView)e.Item.DataItem;
            int idVenda = Convert.ToInt32(row["IdVenda"]);

            Repeater rptItensVenda = (Repeater)e.Item.FindControl("rptItensVenda");

            // Carregar itens da venda
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        P.NomeProduto,
                        PL.NomePlataforma,
                        VI.Quantidade,
                        VI.PrecoUnitario,
                        (VI.Quantidade * VI.PrecoUnitario) AS Subtotal
                    FROM VendaItens VI
                    INNER JOIN Produtos P ON VI.IdProduto = P.IdProduto
                    INNER JOIN Plataformas PL ON P.IdPlataforma = PL.IdPlataforma
                    WHERE VI.IdVenda = @IdVenda
                    ORDER BY P.NomeProduto";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IdVenda", idVenda);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dt = new DataTable();

                connection.Open();
                adapter.Fill(dt);
                connection.Close();

                rptItensVenda.DataSource = dt;
                rptItensVenda.DataBind();
            }
        }
    }

    private void ConfigurarPaginacao(int totalVendas)
    {
        int totalPaginas = (int)Math.Ceiling((double)totalVendas / vendasPorPagina);

        litVendasExibidas.Text = Math.Min(vendasPorPagina, totalVendas).ToString();
        litTotalRegistros.Text = totalVendas.ToString();
        litPaginaAtual.Text = $"{paginaAtual} de {totalPaginas}";

        btnAnterior.Enabled = (paginaAtual > 1);
        btnProximo.Enabled = (paginaAtual < totalPaginas);
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        paginaAtual = 1;
        CarregarVendas();
        CarregarResumo();
    }

    protected void btnLimpar_Click(object sender, EventArgs e)
    {
        txtDataInicio.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
        txtDataFim.Text = DateTime.Now.ToString("yyyy-MM-dd");
        txtCliente.Text = "";

        paginaAtual = 1;
        CarregarVendas();
        CarregarResumo();
    }

    protected void btnAnterior_Click(object sender, EventArgs e)
    {
        paginaAtual--;
        CarregarVendas();
    }

    protected void btnProximo_Click(object sender, EventArgs e)
    {
        paginaAtual++;
        CarregarVendas();
    }

    // Métodos auxiliares para formatação
    public string FormatDateTime(object data)
    {
        if (data == null || data == DBNull.Value) return "N/A";
        return Convert.ToDateTime(data).ToString("dd/MM/yyyy HH:mm");
    }

    public string FormatDateTimeDetailed(object data)
    {
        if (data == null || data == DBNull.Value) return "N/A";
        return Convert.ToDateTime(data).ToString("dd/MM/yyyy 'às' HH:mm:ss");
    }

    public string FormatCurrency(object valor)
    {
        if (valor == null || valor == DBNull.Value) return "R$ 0,00";

        decimal valorDecimal;
        if (decimal.TryParse(valor.ToString(), out valorDecimal))
        {
            return string.Format("R$ {0:N2}", valorDecimal);
        }

        return "R$ 0,00";
    }
}