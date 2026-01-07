<%@ WebHandler Language="C#" Class="ObterQuantidadeCarrinho" %>

using System;
using System.Web;
using System.Data;
using System.Web.SessionState; // necessário para Session

public class ObterQuantidadeCarrinho : IHttpHandler, IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";

        int quantidade = 0;

        if (context.Session["Carrinho"] != null)
        {
            DataTable carrinho = (DataTable)context.Session["Carrinho"];
            foreach (DataRow row in carrinho.Rows)
            {
                quantidade += Convert.ToInt32(row["Quantidade"]);
            }
        }
        else if (context.Session["TotalItensCarrinho"] != null)
        {
            quantidade = Convert.ToInt32(context.Session["TotalItensCarrinho"]);
        }

        context.Response.Write(quantidade.ToString());
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
