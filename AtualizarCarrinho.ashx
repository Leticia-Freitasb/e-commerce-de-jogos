<%@ WebHandler Language="C#" Class="AtualizarCarrinho" %>

using System;
using System.Web;
using System.Data;

public class AtualizarCarrinho : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        context.Response.ContentType = "text/plain";
        
        try
        {
            int idProduto = Convert.ToInt32(context.Request.Form["idProduto"]);
            int quantidade = Convert.ToInt32(context.Request.Form["quantidade"]);
            
            // Atualizar carrinho na sessão
            if (context.Session["Carrinho"] != null)
            {
                DataTable carrinho = (DataTable)context.Session["Carrinho"];
                DataRow[] rows = carrinho.Select("IdProduto = " + idProduto);
                
                if (rows.Length > 0)
                {
                    rows[0]["Quantidade"] = quantidade;
                    context.Session["Carrinho"] = carrinho;
                    
                    // Atualizar contador total
                    int totalItens = 0;
                    foreach (DataRow row in carrinho.Rows)
                    {
                        totalItens += Convert.ToInt32(row["Quantidade"]);
                    }
                    context.Session["TotalItensCarrinho"] = totalItens;
                    
                    context.Response.Write("OK");
                }
                else
                {
                    context.Response.Write("ERRO: Produto não encontrado no carrinho");
                }
            }
            else
            {
                context.Response.Write("ERRO: Carrinho não encontrado");
            }
        }
        catch (Exception ex)
        {
            context.Response.Write("ERRO: " + ex.Message);
        }
    }
    
    public bool IsReusable {
        get {
            return false;
        }
    }
}