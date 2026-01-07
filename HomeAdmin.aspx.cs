using System;
using System.Data.SqlClient;
using System.Configuration;

public partial class HomeAdmin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CarregarDashboard();
        }
    }

    private void CarregarDashboard()
    {
        string connStr = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();

            // Vendas Hoje (quantidade total de itens vendidos hoje)
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(SUM(VI.Quantidade), 0) 
                  FROM VendaItens VI
                  INNER JOIN Vendas V ON VI.IdVenda = V.IdVenda
                  WHERE CAST(V.DataVenda AS DATE) = CAST(GETDATE() AS DATE)", conn))
            {
                litVendasHoje.Text = cmd.ExecuteScalar().ToString();
            }

            // Clientes Cadastrados
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Usuarios WHERE Perfil = 'Cliente'", conn))
            {
                litClientes.Text = cmd.ExecuteScalar().ToString();
            }

            // Produtos Disponíveis
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Produtos WHERE Estoque > 0", conn))
            {
                litProdutos.Text = cmd.ExecuteScalar().ToString();
            }

            // Valor Total do Dia (soma do preço * quantidade)
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(SUM(VI.PrecoUnitario * VI.Quantidade), 0) 
                  FROM VendaItens VI
                  INNER JOIN Vendas V ON VI.IdVenda = V.IdVenda
                  WHERE CAST(V.DataVenda AS DATE) = CAST(GETDATE() AS DATE)", conn))
            {
                decimal valorTotal = Convert.ToDecimal(cmd.ExecuteScalar());
                litVendasPendentes.Text = valorTotal.ToString("C2"); // Formata como moeda
            }
        }
    }
}
