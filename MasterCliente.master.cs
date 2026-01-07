using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    string connectionString = System.Configuration.ConfigurationManager
        .ConnectionStrings["MinhaConexao"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CarregarGeneros();
            CarregarDesenvolvedores();
            CarregarPublicadoras();
            CarregarClassificacoes();
            CarregarPlataformas();
            AtualizarContadorCarrinho();
        }
    }
    private void AtualizarContadorCarrinho()
    {
        int totalItens = 0;

        if (Session["Carrinho"] != null)
        {
            DataTable carrinho = (DataTable)Session["Carrinho"];
            foreach (DataRow row in carrinho.Rows)
            {
                totalItens += Convert.ToInt32(row["Quantidade"]);
            }
        }
        else if (Session["TotalItensCarrinho"] != null)
        {
            totalItens = Convert.ToInt32(Session["TotalItensCarrinho"]);
        }

        contadorCarrinho.InnerText = totalItens.ToString();
    }
    // Gêneros
    private void CarregarGeneros()
    {
        string query = @"
        SELECT g.IdGenero, g.NomeGenero, COUNT(p.IdProduto) AS Total
        FROM Generos g
        LEFT JOIN ProdutoGeneros pg ON g.IdGenero = pg.IdGenero
        LEFT JOIN Produtos p ON pg.IdProduto = p.IdProduto AND p.TipoProduto = 'Jogo'
        GROUP BY g.IdGenero, g.NomeGenero
        ORDER BY g.NomeGenero";
        BindRepeater(rptGeneros, query);
    }

    // Desenvolvedores
    private void CarregarDesenvolvedores()
    {
        string query = @"
        SELECT d.IdDesenvolvedor, d.NomeDesenvolvedor, COUNT(p.IdProduto) AS Total
        FROM Desenvolvedores d
        LEFT JOIN Produtos p ON p.IdDesenvolvedor = d.IdDesenvolvedor AND p.TipoProduto = 'Jogo'
        GROUP BY d.IdDesenvolvedor, d.NomeDesenvolvedor
        ORDER BY d.NomeDesenvolvedor";
        BindRepeater(rptDesenvolvedores, query);
    }

    // Publicadoras
    private void CarregarPublicadoras()
    {
        string query = @"
        SELECT pu.IdPublicadora, pu.NomePublicadora, COUNT(p.IdProduto) AS Total
        FROM Publicadoras pu
        LEFT JOIN Produtos p ON p.IdPublicadora = pu.IdPublicadora AND p.TipoProduto = 'Jogo'
        GROUP BY pu.IdPublicadora, pu.NomePublicadora
        ORDER BY pu.NomePublicadora";
        BindRepeater(rptPublicadoras, query);
    }

    // Classificações
    private void CarregarClassificacoes()
    {
        string query = @"
        SELECT c.IdClassificacao, c.NomeClassificacao, COUNT(p.IdProduto) AS Total
        FROM Classificacoes c
        LEFT JOIN Produtos p ON p.IdClassificacao = c.IdClassificacao AND p.TipoProduto = 'Jogo'
        GROUP BY c.IdClassificacao, c.NomeClassificacao
        ORDER BY c.NomeClassificacao";
        BindRepeater(rptClassificacoes, query);
    }

    // Plataformas
    private void CarregarPlataformas()
    {
        string query = @"
        SELECT pl.IdPlataforma, pl.NomePlataforma, COUNT(p.IdProduto) AS Total
        FROM Plataformas pl
        LEFT JOIN Produtos p ON p.IdPlataforma = pl.IdPlataforma AND p.TipoProduto = 'Jogo'
        GROUP BY pl.IdPlataforma, pl.NomePlataforma
        ORDER BY pl.NomePlataforma";
        BindRepeater(rptPlataformas, query);
    }

    // Método auxiliar para evitar repetição
    private void BindRepeater(Repeater rpt, string query)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            conn.Open();
            rpt.DataSource = cmd.ExecuteReader();
            rpt.DataBind();
        }
    }


    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string termoPesquisa = txtPesquisa.Text.Trim();
        if (!string.IsNullOrEmpty(termoPesquisa))
        {
            Response.Redirect($"HomeClienteProdutos.aspx?pesquisa={Server.UrlEncode(termoPesquisa)}");
        }
        else
        {
            Response.Redirect("HomeClienteProdutos.aspx");
        }
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("Login.aspx");
    }
}
