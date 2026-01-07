using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

public partial class Categorias : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CarregarTodos();
        }
    }

    private void CarregarTodos()
    {
        CarregarGrid("SELECT * FROM Classificacoes", GridViewClassificacao);
        CarregarGrid("SELECT * FROM Desenvolvedores", GridViewDesenvolvedor);
        CarregarGrid("SELECT * FROM Publicadoras", GridViewPublicadora);
        CarregarGrid("SELECT * FROM Generos", GridViewGenero);
        CarregarGrid("SELECT * FROM Plataformas", GridViewPlataforma);
    }

    private void CarregarGrid(string sql, GridView grid)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            grid.DataSource = dt;
            grid.DataBind();
        }
    }

    private void Inserir(string tabela, string coluna, string valor)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand($"INSERT INTO {tabela} ({coluna}) VALUES (@valor)", con);
            cmd.Parameters.AddWithValue("@valor", valor);
            cmd.ExecuteNonQuery();
        }
    }

    private void Atualizar(string tabela, string coluna, string valor, string idColuna, int id)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand($"UPDATE {tabela} SET {coluna}=@valor WHERE {idColuna}=@id", con);
            cmd.Parameters.AddWithValue("@valor", valor);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private void Deletar(string tabela, string idColuna, int id)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand($"DELETE FROM {tabela} WHERE {idColuna}=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    #region Adicionar
    protected void btnAddClassificacao_Click(object sender, EventArgs e)
    {
        Inserir("Classificacoes", "NomeClassificacao", txtClassificacao.Text.Trim());
        txtClassificacao.Text = "";
        CarregarGrid("SELECT * FROM Classificacoes", GridViewClassificacao);
    }

    protected void btnAddDesenvolvedor_Click(object sender, EventArgs e)
    {
        Inserir("Desenvolvedores", "NomeDesenvolvedor", txtDesenvolvedor.Text.Trim());
        txtDesenvolvedor.Text = "";
        CarregarGrid("SELECT * FROM Desenvolvedores", GridViewDesenvolvedor);
    }

    protected void btnAddPublicadora_Click(object sender, EventArgs e)
    {
        Inserir("Publicadoras", "NomePublicadora", txtPublicadora.Text.Trim());
        txtPublicadora.Text = "";
        CarregarGrid("SELECT * FROM Publicadoras", GridViewPublicadora);
    }

    protected void btnAddGenero_Click(object sender, EventArgs e)
    {
        Inserir("Generos", "NomeGenero", txtGenero.Text.Trim());
        txtGenero.Text = "";
        CarregarGrid("SELECT * FROM Generos", GridViewGenero);
    }

    protected void btnAddPlataforma_Click(object sender, EventArgs e)
    {
        Inserir("Plataformas", "NomePlataforma", txtPlataforma.Text.Trim());
        txtPlataforma.Text = "";
        CarregarGrid("SELECT * FROM Plataformas", GridViewPlataforma);
    }
    #endregion

    #region CRUD Classificacoes
    protected void GridViewClassificacao_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridViewClassificacao.EditIndex = e.NewEditIndex;
        CarregarGrid("SELECT * FROM Classificacoes", GridViewClassificacao);
    }

    protected void GridViewClassificacao_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridViewClassificacao.EditIndex = -1;
        CarregarGrid("SELECT * FROM Classificacoes", GridViewClassificacao);
    }

    protected void GridViewClassificacao_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int id = (int)GridViewClassificacao.DataKeys[e.RowIndex].Value;
        string nome = ((TextBox)GridViewClassificacao.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();
        Atualizar("Classificacoes", "NomeClassificacao", nome, "IdClassificacao", id);
        GridViewClassificacao.EditIndex = -1;
        CarregarGrid("SELECT * FROM Classificacoes", GridViewClassificacao);
    }

    protected void GridViewClassificacao_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = (int)GridViewClassificacao.DataKeys[e.RowIndex].Value;
        Deletar("Classificacoes", "IdClassificacao", id);
        CarregarGrid("SELECT * FROM Classificacoes", GridViewClassificacao);
    }
    #endregion

    #region CRUD Desenvolvedores
    protected void GridViewDesenvolvedor_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridViewDesenvolvedor.EditIndex = e.NewEditIndex;
        CarregarGrid("SELECT * FROM Desenvolvedores", GridViewDesenvolvedor);
    }

    protected void GridViewDesenvolvedor_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridViewDesenvolvedor.EditIndex = -1;
        CarregarGrid("SELECT * FROM Desenvolvedores", GridViewDesenvolvedor);
    }

    protected void GridViewDesenvolvedor_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int id = (int)GridViewDesenvolvedor.DataKeys[e.RowIndex].Value;
        string nome = ((TextBox)GridViewDesenvolvedor.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();
        Atualizar("Desenvolvedores", "NomeDesenvolvedor", nome, "IdDesenvolvedor", id);
        GridViewDesenvolvedor.EditIndex = -1;
        CarregarGrid("SELECT * FROM Desenvolvedores", GridViewDesenvolvedor);
    }

    protected void GridViewDesenvolvedor_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = (int)GridViewDesenvolvedor.DataKeys[e.RowIndex].Value;
        Deletar("Desenvolvedores", "IdDesenvolvedor", id);
        CarregarGrid("SELECT * FROM Desenvolvedores", GridViewDesenvolvedor);
    }
    #endregion

    #region CRUD Publicadoras
    protected void GridViewPublicadora_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridViewPublicadora.EditIndex = e.NewEditIndex;
        CarregarGrid("SELECT * FROM Publicadoras", GridViewPublicadora);
    }

    protected void GridViewPublicadora_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridViewPublicadora.EditIndex = -1;
        CarregarGrid("SELECT * FROM Publicadoras", GridViewPublicadora);
    }

    protected void GridViewPublicadora_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int id = (int)GridViewPublicadora.DataKeys[e.RowIndex].Value;
        string nome = ((TextBox)GridViewPublicadora.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();
        Atualizar("Publicadoras", "NomePublicadora", nome, "IdPublicadora", id);
        GridViewPublicadora.EditIndex = -1;
        CarregarGrid("SELECT * FROM Publicadoras", GridViewPublicadora);
    }

    protected void GridViewPublicadora_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = (int)GridViewPublicadora.DataKeys[e.RowIndex].Value;
        Deletar("Publicadoras", "IdPublicadora", id);
        CarregarGrid("SELECT * FROM Publicadoras", GridViewPublicadora);
    }
    #endregion

    #region CRUD Generos
    protected void GridViewGenero_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridViewGenero.EditIndex = e.NewEditIndex;
        CarregarGrid("SELECT * FROM Generos", GridViewGenero);
    }

    protected void GridViewGenero_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridViewGenero.EditIndex = -1;
        CarregarGrid("SELECT * FROM Generos", GridViewGenero);
    }

    protected void GridViewGenero_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int id = (int)GridViewGenero.DataKeys[e.RowIndex].Value;
        string nome = ((TextBox)GridViewGenero.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();
        Atualizar("Generos", "NomeGenero", nome, "IdGenero", id);
        GridViewGenero.EditIndex = -1;
        CarregarGrid("SELECT * FROM Generos", GridViewGenero);
    }

    protected void GridViewGenero_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = (int)GridViewGenero.DataKeys[e.RowIndex].Value;
        Deletar("Generos", "IdGenero", id);
        CarregarGrid("SELECT * FROM Generos", GridViewGenero);
    }
    #endregion

    #region CRUD Plataformas
    protected void GridViewPlataforma_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridViewPlataforma.EditIndex = e.NewEditIndex;
        CarregarGrid("SELECT * FROM Plataformas", GridViewPlataforma);
    }

    protected void GridViewPlataforma_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridViewPlataforma.EditIndex = -1;
        CarregarGrid("SELECT * FROM Plataformas", GridViewPlataforma);
    }

    protected void GridViewPlataforma_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int id = (int)GridViewPlataforma.DataKeys[e.RowIndex].Value;
        string nome = ((TextBox)GridViewPlataforma.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();
        Atualizar("Plataformas", "NomePlataforma", nome, "IdPlataforma", id);
        GridViewPlataforma.EditIndex = -1;
        CarregarGrid("SELECT * FROM Plataformas", GridViewPlataforma);
    }

    protected void GridViewPlataforma_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int id = (int)GridViewPlataforma.DataKeys[e.RowIndex].Value;
        Deletar("Plataformas", "IdPlataforma", id);
        CarregarGrid("SELECT * FROM Plataformas", GridViewPlataforma);
    }
    #endregion
}
