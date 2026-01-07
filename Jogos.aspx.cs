using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

public partial class Jogos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CarregarDropDowns();
            CarregarGrids();
        }
    }

    // Validação personalizada para gêneros
    protected void cvGeneros_ServerValidate(object source, ServerValidateEventArgs args)
    {
        // Verificar se pelo menos um gênero foi selecionado
        args.IsValid = false;
        foreach (ListItem item in cblGeneros.Items)
        {
            if (item.Selected)
            {
                args.IsValid = true;
                break;
            }
        }
    }

    private void CarregarDropDowns()
    {
        string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            // Carregar Classificações
            SqlCommand cmdClass = new SqlCommand("SELECT IdClassificacao, NomeClassificacao FROM Classificacoes", con);
            con.Open();
            ddlClassificacao.DataSource = cmdClass.ExecuteReader();
            ddlClassificacao.DataTextField = "NomeClassificacao";
            ddlClassificacao.DataValueField = "IdClassificacao";
            ddlClassificacao.DataBind();
            ddlClassificacao.Items.Insert(0, new ListItem("Selecione...", ""));
            con.Close();

            // Carregar Desenvolvedores
            SqlCommand cmdDev = new SqlCommand("SELECT IdDesenvolvedor, NomeDesenvolvedor FROM Desenvolvedores", con);
            con.Open();
            ddlDesenvolvedor.DataSource = cmdDev.ExecuteReader();
            ddlDesenvolvedor.DataTextField = "NomeDesenvolvedor";
            ddlDesenvolvedor.DataValueField = "IdDesenvolvedor";
            ddlDesenvolvedor.DataBind();
            ddlDesenvolvedor.Items.Insert(0, new ListItem("Selecione...", ""));
            con.Close();

            // Carregar Publicadoras
            SqlCommand cmdPub = new SqlCommand("SELECT IdPublicadora, NomePublicadora FROM Publicadoras", con);
            con.Open();
            ddlPublicadora.DataSource = cmdPub.ExecuteReader();
            ddlPublicadora.DataTextField = "NomePublicadora";
            ddlPublicadora.DataValueField = "IdPublicadora";
            ddlPublicadora.DataBind();
            ddlPublicadora.Items.Insert(0, new ListItem("Selecione...", ""));
            con.Close();

            // Carregar Plataformas para Jogos
            SqlCommand cmdPlatJogo = new SqlCommand("SELECT IdPlataforma, NomePlataforma FROM Plataformas", con);
            con.Open();
            ddlPlataformaJogo.DataSource = cmdPlatJogo.ExecuteReader();
            ddlPlataformaJogo.DataTextField = "NomePlataforma";
            ddlPlataformaJogo.DataValueField = "IdPlataforma";
            ddlPlataformaJogo.DataBind();
            ddlPlataformaJogo.Items.Insert(0, new ListItem("Selecione...", ""));
            con.Close();

            // Carregar Plataformas para Gift Cards
            SqlCommand cmdPlatGift = new SqlCommand("SELECT IdPlataforma, NomePlataforma FROM Plataformas", con);
            con.Open();
            ddlPlataformaGift.DataSource = cmdPlatGift.ExecuteReader();
            ddlPlataformaGift.DataTextField = "NomePlataforma";
            ddlPlataformaGift.DataValueField = "IdPlataforma";
            ddlPlataformaGift.DataBind();
            ddlPlataformaGift.Items.Insert(0, new ListItem("Selecione...", ""));
            con.Close();

            // Carregar Gêneros
            SqlCommand cmdGen = new SqlCommand("SELECT IdGenero, NomeGenero FROM Generos", con);
            con.Open();
            cblGeneros.DataSource = cmdGen.ExecuteReader();
            cblGeneros.DataTextField = "NomeGenero";
            cblGeneros.DataValueField = "IdGenero";
            cblGeneros.DataBind();
            con.Close();
        }
    }

    private void CarregarGrids()
    {
        string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            // Carregar Jogos com todas as informações relacionadas
            SqlCommand cmdJogos = new SqlCommand(@"
            SELECT 
                p.IdProduto, 
                p.NomeProduto, 
                p.Preco, 
                p.Estoque, 
                p.Ativo,
                plat.NomePlataforma,
                c.NomeClassificacao,
                d.NomeDesenvolvedor,
                pub.NomePublicadora,
                ISNULL(STUFF((SELECT ', ' + g.NomeGenero 
                       FROM ProdutoGeneros pg 
                       INNER JOIN Generos g ON pg.IdGenero = g.IdGenero 
                       WHERE pg.IdProduto = p.IdProduto 
                       FOR XML PATH('')), 1, 2, ''), 'Nenhum') AS Generos
            FROM Produtos p 
            INNER JOIN Plataformas plat ON p.IdPlataforma = plat.IdPlataforma 
            LEFT JOIN Classificacoes c ON p.IdClassificacao = c.IdClassificacao
            LEFT JOIN Desenvolvedores d ON p.IdDesenvolvedor = d.IdDesenvolvedor
            LEFT JOIN Publicadoras pub ON p.IdPublicadora = pub.IdPublicadora
            WHERE p.TipoProduto = 'Jogo'", con);

            SqlDataAdapter da = new SqlDataAdapter(cmdJogos);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvJogos.DataSource = dt;
            gvJogos.DataBind();

            // Carregar Gift Cards
            SqlCommand cmdGifts = new SqlCommand(@"
            SELECT p.IdProduto, p.NomeProduto, p.Preco, p.Estoque, plat.NomePlataforma, p.Ativo
            FROM Produtos p 
            INNER JOIN Plataformas plat ON p.IdPlataforma = plat.IdPlataforma 
            WHERE p.TipoProduto = 'GiftCard'", con);

            SqlDataAdapter daGifts = new SqlDataAdapter(cmdGifts);
            DataTable dtGifts = new DataTable();
            daGifts.Fill(dtGifts);

            gvGiftCards.DataSource = dtGifts;
            gvGiftCards.DataBind();
        }
    }

    protected void btnSalvarJogo_Click(object sender, EventArgs e)
    {
        // Validar a página antes de prosseguir
        Page.Validate("Jogo");

        // Verificar se a validação do CustomValidator passou
        if (!cvGeneros.IsValid)
        {
            // A validação de gêneros falhou, não continuar
            return;
        }

        // Verificar se todas as outras validações passaram
        if (!Page.IsValid)
            return;

        string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
        int idProduto = int.Parse(hfEditId.Value);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            if (idProduto == 0) // Novo registro
            {
                // Inserir no Produtos
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Produtos (NomeProduto, Preco, Estoque, IdPlataforma, TipoProduto, IdClassificacao, IdDesenvolvedor, IdPublicadora) 
                  OUTPUT INSERTED.IdProduto
                  VALUES (@Nome, @Preco, @Estoque, @IdPlataforma, 'Jogo', @IdClassificacao, @IdDesenvolvedor, @IdPublicadora)", con);

                cmd.Parameters.AddWithValue("@Nome", txtNomeJogo.Text);
                cmd.Parameters.AddWithValue("@Preco", decimal.Parse(txtPrecoJogo.Text));
                cmd.Parameters.AddWithValue("@Estoque", int.Parse(txtEstoqueJogo.Text));
                cmd.Parameters.AddWithValue("@IdPlataforma", ddlPlataformaJogo.SelectedValue);
                cmd.Parameters.AddWithValue("@IdClassificacao", ddlClassificacao.SelectedValue);
                cmd.Parameters.AddWithValue("@IdDesenvolvedor", ddlDesenvolvedor.SelectedValue);
                cmd.Parameters.AddWithValue("@IdPublicadora", ddlPublicadora.SelectedValue);

                idProduto = (int)cmd.ExecuteScalar();
            }
            else // Atualizar registro existente
            {
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE Produtos 
                  SET NomeProduto = @Nome, Preco = @Preco, Estoque = @Estoque, 
                      IdPlataforma = @IdPlataforma, IdClassificacao = @IdClassificacao, 
                      IdDesenvolvedor = @IdDesenvolvedor, IdPublicadora = @IdPublicadora
                  WHERE IdProduto = @IdProduto", con);

                cmd.Parameters.AddWithValue("@Nome", txtNomeJogo.Text);
                cmd.Parameters.AddWithValue("@Preco", decimal.Parse(txtPrecoJogo.Text));
                cmd.Parameters.AddWithValue("@Estoque", int.Parse(txtEstoqueJogo.Text));
                cmd.Parameters.AddWithValue("@IdPlataforma", ddlPlataformaJogo.SelectedValue);
                cmd.Parameters.AddWithValue("@IdClassificacao", ddlClassificacao.SelectedValue);
                cmd.Parameters.AddWithValue("@IdDesenvolvedor", ddlDesenvolvedor.SelectedValue);
                cmd.Parameters.AddWithValue("@IdPublicadora", ddlPublicadora.SelectedValue);
                cmd.Parameters.AddWithValue("@IdProduto", idProduto);

                cmd.ExecuteNonQuery();

                // Remover gêneros existentes
                SqlCommand cmdDeleteGeneros = new SqlCommand("DELETE FROM ProdutoGeneros WHERE IdProduto = @IdProduto", con);
                cmdDeleteGeneros.Parameters.AddWithValue("@IdProduto", idProduto);
                cmdDeleteGeneros.ExecuteNonQuery();
            }

            // Inserir Gêneros
            foreach (ListItem item in cblGeneros.Items)
            {
                if (item.Selected)
                {
                    SqlCommand cmdGen = new SqlCommand("INSERT INTO ProdutoGeneros (IdProduto, IdGenero) VALUES (@IdProduto, @IdGenero)", con);
                    cmdGen.Parameters.AddWithValue("@IdProduto", idProduto);
                    cmdGen.Parameters.AddWithValue("@IdGenero", item.Value);
                    cmdGen.ExecuteNonQuery();
                }
            }
        }

        CarregarGrids();
        LimparFormularioJogo();
        hfEditId.Value = "0";
        btnCancelarEdicao.Visible = false;
    }

    protected void btnCancelarEdicao_Click(object sender, EventArgs e)
    {
        LimparFormularioJogo();
        hfEditId.Value = "0";
        btnCancelarEdicao.Visible = false;
    }

    private void PreencherFormularioJogo(int idProduto)
    {
        string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // Buscar dados do produto
            SqlCommand cmd = new SqlCommand(@"
                SELECT NomeProduto, Preco, Estoque, IdPlataforma, IdClassificacao, IdDesenvolvedor, IdPublicadora 
                FROM Produtos 
                WHERE IdProduto = @IdProduto", con);
            cmd.Parameters.AddWithValue("@IdProduto", idProduto);

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtNomeJogo.Text = reader["NomeProduto"].ToString();
                txtPrecoJogo.Text = reader["Preco"].ToString();
                txtEstoqueJogo.Text = reader["Estoque"].ToString();
                ddlPlataformaJogo.SelectedValue = reader["IdPlataforma"].ToString();
                ddlClassificacao.SelectedValue = reader["IdClassificacao"].ToString();
                ddlDesenvolvedor.SelectedValue = reader["IdDesenvolvedor"].ToString();
                ddlPublicadora.SelectedValue = reader["IdPublicadora"].ToString();
            }
            reader.Close();

            // Buscar gêneros selecionados
            SqlCommand cmdGeneros = new SqlCommand(@"
                SELECT IdGenero 
                FROM ProdutoGeneros 
                WHERE IdProduto = @IdProduto", con);
            cmdGeneros.Parameters.AddWithValue("@IdProduto", idProduto);

            SqlDataReader readerGeneros = cmdGeneros.ExecuteReader();
            while (readerGeneros.Read())
            {
                string idGenero = readerGeneros["IdGenero"].ToString();
                ListItem item = cblGeneros.Items.FindByValue(idGenero);
                if (item != null)
                {
                    item.Selected = true;
                }
            }
            readerGeneros.Close();
        }

        hfEditId.Value = idProduto.ToString();
        btnCancelarEdicao.Visible = true;
    }

    protected void gvJogos_RowEditing(object sender, GridViewEditEventArgs e)
    {
        int idProduto = Convert.ToInt32(gvJogos.DataKeys[e.NewEditIndex].Value);
        PreencherFormularioJogo(idProduto);
        e.Cancel = true; // Cancelar a edição padrão do GridView
    }

    protected void gvJogos_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {

    }

    protected void gvJogos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvJogos.EditIndex = -1;
        CarregarGrids();
    }

    protected void gvJogos_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int idProduto = Convert.ToInt32(gvJogos.DataKeys[e.RowIndex].Value);
        string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // Exclusão lógica (soft delete) - apenas marca como inativo
            SqlCommand cmd = new SqlCommand(
                "UPDATE Produtos SET Ativo = 0 WHERE IdProduto = @IdProduto", con);
            cmd.Parameters.AddWithValue("@IdProduto", idProduto);
            cmd.ExecuteNonQuery();
        }

        CarregarGrids();

        ScriptManager.RegisterStartupScript(this, this.GetType(), "softDeleteSuccess",
            "alert('Produto desativado com sucesso. Ele não aparecerá mais para os clientes.');", true);
    }

    protected void gvJogos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && gvJogos.EditIndex == e.Row.RowIndex)
        {
            // Preencher os DropDownLists no modo de edição do GridView
            DropDownList ddlClassificacaoGrid = (DropDownList)e.Row.FindControl("ddlClassificacaoGrid");
            DropDownList ddlDesenvolvedorGrid = (DropDownList)e.Row.FindControl("ddlDesenvolvedorGrid");
            DropDownList ddlPublicadoraGrid = (DropDownList)e.Row.FindControl("ddlPublicadoraGrid");
            DropDownList ddlPlataformaGrid = (DropDownList)e.Row.FindControl("ddlPlataformaGrid");

            if (ddlClassificacaoGrid != null)
            {
                string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("SELECT IdClassificacao, NomeClassificacao FROM Classificacoes", con);
                    con.Open();
                    ddlClassificacaoGrid.DataSource = cmd.ExecuteReader();
                    ddlClassificacaoGrid.DataTextField = "NomeClassificacao";
                    ddlClassificacaoGrid.DataValueField = "IdClassificacao";
                    ddlClassificacaoGrid.DataBind();

                    // Selecionar o valor atual usando DataBinder.Eval
                    int idClassificacao = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "IdClassificacao"));
                    ddlClassificacaoGrid.SelectedValue = idClassificacao.ToString();
                }
            }

            if (ddlDesenvolvedorGrid != null)
            {
                string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("SELECT IdDesenvolvedor, NomeDesenvolvedor FROM Desenvolvedores", con);
                    con.Open();
                    ddlDesenvolvedorGrid.DataSource = cmd.ExecuteReader();
                    ddlDesenvolvedorGrid.DataTextField = "NomeDesenvolvedor";
                    ddlDesenvolvedorGrid.DataValueField = "IdDesenvolvedor";
                    ddlDesenvolvedorGrid.DataBind();

                    // Selecionar o valor atual usando DataBinder.Eval
                    int idDesenvolvedor = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "IdDesenvolvedor"));
                    ddlDesenvolvedorGrid.SelectedValue = idDesenvolvedor.ToString();
                }
            }

            if (ddlPublicadoraGrid != null)
            {
                string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("SELECT IdPublicadora, NomePublicadora FROM Publicadoras", con);
                    con.Open();
                    ddlPublicadoraGrid.DataSource = cmd.ExecuteReader();
                    ddlPublicadoraGrid.DataTextField = "NomePublicadora";
                    ddlPublicadoraGrid.DataValueField = "IdPublicadora";
                    ddlPublicadoraGrid.DataBind();

                    // Selecionar o valor atual usando DataBinder.Eval
                    int idPublicadora = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "IdPublicadora"));
                    ddlPublicadoraGrid.SelectedValue = idPublicadora.ToString();
                }
            }

            if (ddlPlataformaGrid != null)
            {
                string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("SELECT IdPlataforma, NomePlataforma FROM Plataformas", con);
                    con.Open();
                    ddlPlataformaGrid.DataSource = cmd.ExecuteReader();
                    ddlPlataformaGrid.DataTextField = "NomePlataforma";
                    ddlPlataformaGrid.DataValueField = "IdPlataforma";
                    ddlPlataformaGrid.DataBind();

                    // Selecionar o valor atual usando DataBinder.Eval
                    int idPlataforma = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "IdPlataforma"));
                    ddlPlataformaGrid.SelectedValue = idPlataforma.ToString();
                }
            }
        }
    }

    // Implementar métodos para gvGiftCards
    protected void gvGiftCards_RowEditing(object sender, GridViewEditEventArgs e)
    {
        int idProduto = Convert.ToInt32(gvGiftCards.DataKeys[e.NewEditIndex].Value);
        PreencherFormularioGiftCard(idProduto);
        e.Cancel = true; // Cancelar a edição padrão do GridView
    }

    protected void gvGiftCards_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {

    }

    protected void gvGiftCards_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvGiftCards.EditIndex = -1;
        CarregarGrids();
    }

    protected void gvGiftCards_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int idProduto = Convert.ToInt32(gvGiftCards.DataKeys[e.RowIndex].Value);
        string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // Exclusão lógica (soft delete)
            SqlCommand cmd = new SqlCommand(
                "UPDATE Produtos SET Ativo = 0 WHERE IdProduto = @IdProduto", con);
            cmd.Parameters.AddWithValue("@IdProduto", idProduto);
            cmd.ExecuteNonQuery();
        }

        CarregarGrids();

        ScriptManager.RegisterStartupScript(this, this.GetType(), "softDeleteSuccessGift",
            "alert('Gift Card desativado com sucesso. Ele não aparecerá mais para os clientes.');", true);
    }

    protected void gvGiftCards_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && gvGiftCards.EditIndex == e.Row.RowIndex)
        {
            // Preencher os DropDownLists no modo de edição do GridView
            DropDownList ddlPlataformaGrid = (DropDownList)e.Row.FindControl("ddlPlataformaGrid");

            if (ddlPlataformaGrid != null)
            {
                string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("SELECT IdPlataforma, NomePlataforma FROM Plataformas", con);
                    con.Open();
                    ddlPlataformaGrid.DataSource = cmd.ExecuteReader();
                    ddlPlataformaGrid.DataTextField = "NomePlataforma";
                    ddlPlataformaGrid.DataValueField = "IdPlataforma";
                    ddlPlataformaGrid.DataBind();

                    // Selecionar o valor atual usando DataBinder.Eval
                    int idPlataforma = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "IdPlataforma"));
                    ddlPlataformaGrid.SelectedValue = idPlataforma.ToString();
                }
            }
        }
    }

    private void PreencherFormularioGiftCard(int idProduto)
    {
        string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // Buscar dados do produto
            SqlCommand cmd = new SqlCommand(@"
                SELECT NomeProduto, Preco, Estoque, IdPlataforma 
                FROM Produtos 
                WHERE IdProduto = @IdProduto", con);
            cmd.Parameters.AddWithValue("@IdProduto", idProduto);

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtNomeGiftCard.Text = reader["NomeProduto"].ToString();
                txtValorGiftCard.Text = reader["Preco"].ToString();
                txtEstoqueGiftCard.Text = reader["Estoque"].ToString();
                ddlPlataformaGift.SelectedValue = reader["IdPlataforma"].ToString();
            }
            reader.Close();
        }

        hfEditId.Value = idProduto.ToString();
        btnCancelarEdicao.Visible = true;

        // Mudar para a aba de Gift Cards (se estiver usando abas)
        // pnlGiftCards.Visible = true;
        // pnlJogos.Visible = false;
    }

    protected void btnSalvarGiftCard_Click(object sender, EventArgs e)
    {
        // Validar a página antes de prosseguir
        Page.Validate("GiftCard");
        if (!Page.IsValid) return;

        string cs = ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
        int idProduto = int.Parse(hfEditId.Value);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            if (idProduto == 0) // Novo registro
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Produtos (NomeProduto, Preco, Estoque, IdPlataforma, TipoProduto) VALUES (@Nome, @Valor, @Estoque, @IdPlataforma, 'GiftCard')", con);

                cmd.Parameters.AddWithValue("@Nome", txtNomeGiftCard.Text);
                cmd.Parameters.AddWithValue("@Valor", decimal.Parse(txtValorGiftCard.Text));
                cmd.Parameters.AddWithValue("@Estoque", int.Parse(txtEstoqueGiftCard.Text));
                cmd.Parameters.AddWithValue("@IdPlataforma", ddlPlataformaGift.SelectedValue);

                cmd.ExecuteNonQuery();
            }
            else // Atualizar registro existente
            {
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE Produtos 
                  SET NomeProduto = @Nome, Preco = @Valor, Estoque = @Estoque, IdPlataforma = @IdPlataforma
                  WHERE IdProduto = @IdProduto", con);

                cmd.Parameters.AddWithValue("@Nome", txtNomeGiftCard.Text);
                cmd.Parameters.AddWithValue("@Valor", decimal.Parse(txtValorGiftCard.Text));
                cmd.Parameters.AddWithValue("@Estoque", int.Parse(txtEstoqueGiftCard.Text));
                cmd.Parameters.AddWithValue("@IdPlataforma", ddlPlataformaGift.SelectedValue);
                cmd.Parameters.AddWithValue("@IdProduto", idProduto);

                cmd.ExecuteNonQuery();
            }
        }

        CarregarGrids();
        LimparFormularioGiftCard();
        hfEditId.Value = "0";
        btnCancelarEdicao.Visible = false;
    }

    // Métodos auxiliares para limpar formulários
    private void LimparFormularioJogo()
    {
        txtNomeJogo.Text = "";
        txtPrecoJogo.Text = "";
        txtEstoqueJogo.Text = "";
        ddlClassificacao.SelectedIndex = 0;
        ddlDesenvolvedor.SelectedIndex = 0;
        ddlPublicadora.SelectedIndex = 0;
        ddlPlataformaJogo.SelectedIndex = 0;
        foreach (ListItem item in cblGeneros.Items)
        {
            item.Selected = false;
        }
    }

    private void LimparFormularioGiftCard()
    {
        txtNomeGiftCard.Text = "";
        txtValorGiftCard.Text = "";
        txtEstoqueGiftCard.Text = "";
        ddlPlataformaGift.SelectedIndex = 0;
    }
}