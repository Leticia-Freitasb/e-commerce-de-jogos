using System;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

public partial class Cadastro : System.Web.UI.Page
{
    protected void btnCadastrar_Click(object sender, EventArgs e)
    {
        if (txtSenha.Text != txtConfirmarSenha.Text)
        {
            lblMensagem.Text = "As senhas não coincidem!";
            return;
        }

        // Recupera a connection string do Web.config
        string connectionString = WebConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        string query = "INSERT INTO Usuarios (Nome, Email, Senha, Perfil) VALUES (@Nome, @Email, @Senha, 'Cliente')";

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Senha", txtSenha.Text);

                    cmd.ExecuteNonQuery();
                    Response.Redirect("Login.aspx?cadastro=sucesso");
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("UNIQUE"))
                {
                    lblMensagem.Text = "Este email já está cadastrado!";
                }
                else
                {
                    lblMensagem.Text = "Erro ao cadastrar: " + ex.Message;
                }
            }
        }
    }
}