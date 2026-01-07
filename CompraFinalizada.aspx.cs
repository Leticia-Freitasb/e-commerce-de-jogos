using System;

public partial class CompraFinalizada : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Atualizar contador do carrinho para zero
        Session["TotalItensCarrinho"] = 0;
    }

    protected void btnVoltarHome_Click(object sender, EventArgs e)
    {
        Response.Redirect("HomeClienteProdutos.aspx");
    }

    protected void btnVerHistorico_Click(object sender, EventArgs e)
    {
        Response.Redirect("HistoricoCompras.aspx");
    }
}