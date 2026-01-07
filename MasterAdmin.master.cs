using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

public partial class MasterAdmin : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Não verificar autenticação em páginas de login
        if (Request.Url.AbsolutePath.ToLower().Contains("login.aspx"))
            return;

        // Verificar se o usuário está autenticado apenas se não estiver na página de login
        if (!Page.User.Identity.IsAuthenticated)
        {
            Response.Redirect("~/Login.aspx");
            return;
        }
        if (Session["Perfil"] == null || Session["Perfil"].ToString() != "Admin")
        {
            // Redireciona para a HomeCliente se não for admin
            Response.Redirect("~/HomeCliente.aspx");
        }
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        FormsAuthentication.SignOut();
        Session.Abandon();

        // Limpar cookies de autenticação
        HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, "");
        authCookie.Expires = DateTime.Now.AddYears(-1);
        Response.Cookies.Add(authCookie);

        Response.Redirect("~/Login.aspx");
    }
}