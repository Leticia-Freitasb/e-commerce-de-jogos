using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Security;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Verificar se já está logado
        if (Session["Email"] != null)
        {
            if (Session["Perfil"] != null && Session["Perfil"].ToString() == "Admin")
            {
                Response.Redirect("HomeAdmin.aspx");
            }
            else
            {
                Response.Redirect("HomeCliente.aspx");
            }
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        // Limpar mensagem anterior
        lblMensagem.Text = "";

        // Validar campos
        if (string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtSenha.Text))
        {
            lblMensagem.Text = "Por favor, preencha todos os campos.";
            return;
        }

        string email = txtEmail.Text.Trim();
        string senha = txtSenha.Text;

        try
        {
            string connStr = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = "SELECT IdUsuario, Nome, Perfil FROM Usuarios WHERE Email=@Email AND Senha=@Senha";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Senha", senha);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // Guardar informações na sessão
                    Session["IdUsuario"] = reader["IdUsuario"].ToString();
                    Session["Nome"] = reader["Nome"].ToString();
                    Session["Email"] = email;
                    Session["Perfil"] = reader["Perfil"].ToString();

                    // Criar ticket de autenticação do Forms Authentication
                    bool isPersistent = false; // Se deve manter logado após fechar o navegador
                    FormsAuthenticationTicket authTicket = new FormsAuthenticationTicket(
                        1, // versão
                        email, // nome do usuário
                        DateTime.Now, // data de criação
                        DateTime.Now.AddMinutes(30), // expiração
                        isPersistent, // é persistente?
                        reader["Perfil"].ToString(), // dados do usuário 
                        FormsAuthentication.FormsCookiePath); // caminho do cookie

                    // Criptografar o ticket
                    string encryptedTicket = FormsAuthentication.Encrypt(authTicket);

                    // Criar cookie
                    HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                    if (isPersistent)
                        authCookie.Expires = authTicket.Expiration;

                    // Adicionar cookie à resposta
                    Response.Cookies.Add(authCookie);

                    // Redirecionar com base no perfil
                    if (reader["Perfil"].ToString() == "Admin")
                    {
                        Response.Redirect("~/HomeAdmin.aspx", false); // Página administrativa
                    }
                    else
                    {
                        Response.Redirect("~/HomeCliente.aspx", false); // Página do cliente
                    }

                    // Terminar a execução da página
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                else
                {
                    lblMensagem.Text = "Email ou senha inválidos!";
                }

                reader.Close();
            }
        }
        catch (SqlException ex)
        {
            lblMensagem.Text = "Erro de conexão com o banco de dados. Tente novamente.";
            // Log do erro (em produção, usar um sistema de logging)
            System.Diagnostics.Debug.WriteLine("Erro SQL: " + ex.Message);
        }
        catch (Exception ex)
        {
            lblMensagem.Text = "Ocorreu um erro inesperado. Tente novamente.";
            System.Diagnostics.Debug.WriteLine("Erro: " + ex.Message);
        }
    }
}