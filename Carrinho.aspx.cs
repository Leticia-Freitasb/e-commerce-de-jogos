using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Carrinho : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CarregarCarrinho();
        }
    }

    private void CarregarCarrinho()
    {
        DataTable carrinho = Session["Carrinho"] as DataTable;

        if (carrinho == null || carrinho.Rows.Count == 0)
        {
            pnlCarrinhoVazio.Visible = true;
            pnlCarrinhoItens.Visible = false;
        }
        else
        {
            pnlCarrinhoVazio.Visible = false;
            pnlCarrinhoItens.Visible = true;

            // Verificar estoque antes de exibir os itens
            VerificarEstoqueItens(carrinho);

            rptCarrinho.DataSource = carrinho;
            rptCarrinho.DataBind();

            CalcularTotais(carrinho);
        }
    }

    private void VerificarEstoqueItens(DataTable carrinho)
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            foreach (DataRow row in carrinho.Rows)
            {
                int idProduto = Convert.ToInt32(row["IdProduto"]);
                int quantidadeNoCarrinho = Convert.ToInt32(row["Quantidade"]);

                string query = "SELECT Estoque, NomeProduto FROM Produtos WHERE IdProduto = @IdProduto";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IdProduto", idProduto);

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    int estoqueDisponivel = Convert.ToInt32(reader["Estoque"]);

                    // Se a quantidade no carrinho for maior que o estoque, ajustar
                    if (quantidadeNoCarrinho > estoqueDisponivel)
                    {
                        if (estoqueDisponivel > 0)
                        {
                            row["Quantidade"] = estoqueDisponivel;
                        }
                        else
                        {
                            // Remover item se não há estoque
                            row.Delete();
                        }
                    }
                }
                reader.Close();
            }

            // Remover linhas marcadas para deleção
            carrinho.AcceptChanges();

            Session["Carrinho"] = carrinho;
        }
    }

    private void CalcularTotais(DataTable carrinho)
    {
        decimal subtotal = 0;

        foreach (DataRow row in carrinho.Rows)
        {
            decimal preco = Convert.ToDecimal(row["Preco"]);
            int quantidade = Convert.ToInt32(row["Quantidade"]);
            subtotal += preco * quantidade;
        }

        litSubtotal.Text = FormatarPreco(subtotal);
        litTotal.Text = FormatarPreco(subtotal); // Frete grátis
    }

    protected void rptCarrinho_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int idProduto = Convert.ToInt32(e.CommandArgument);
        DataTable carrinho = Session["Carrinho"] as DataTable;

        if (e.CommandName == "Atualizar")
        {
            TextBox txtQuantidade = (TextBox)e.Item.FindControl("txtQuantidade");
            int novaQuantidade;

            if (int.TryParse(txtQuantidade.Text, out novaQuantidade) && novaQuantidade > 0)
            {
                if (novaQuantidade <= 99) // Limite máximo
                {
                    DataRow[] rows = carrinho.Select($"IdProduto = {idProduto}");
                    if (rows.Length > 0)
                    {
                        // Verificar estoque antes de atualizar
                        int estoqueDisponivel = ObterEstoqueProduto(idProduto);
                        if (novaQuantidade <= estoqueDisponivel)
                        {
                            rows[0]["Quantidade"] = novaQuantidade;
                        }
                        else
                        {
                            // Se exceder o estoque, definir como estoque máximo
                            rows[0]["Quantidade"] = estoqueDisponivel;
                        }
                    }
                }
            }
        }
        else if (e.CommandName == "Remover")
        {
            DataRow[] rows = carrinho.Select($"IdProduto = {idProduto}");
            if (rows.Length > 0)
            {
                carrinho.Rows.Remove(rows[0]);
            }
        }

        Session["Carrinho"] = carrinho;
        CarregarCarrinho();

        // Atualizar contador na master page
        AtualizarContadorCarrinho();
    }

    private int ObterEstoqueProduto(int idProduto)
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "SELECT Estoque FROM Produtos WHERE IdProduto = @IdProduto";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@IdProduto", idProduto);

            connection.Open();
            object result = command.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }

    protected void btnContinuarComprando_Click(object sender, EventArgs e)
    {
        Response.Redirect("HomeClienteProdutos.aspx");
    }

    protected void btnFinalizarCompra_Click(object sender, EventArgs e)
    {
        if (Session["IdUsuario"] == null)
        {
            Response.Redirect("Login.aspx?returnUrl=Carrinho.aspx");
            return;
        }

        DataTable carrinho = Session["Carrinho"] as DataTable;

        if (carrinho == null || carrinho.Rows.Count == 0)
        {
            // Carrinho vazio
            return;
        }

        // Verificar estoque final antes da compra
        if (!VerificarEstoqueFinal(carrinho))
        {
            // Mostrar mensagem de erro - estoque insuficiente
            ScriptManager.RegisterStartupScript(this, this.GetType(), "estoqueInsuficiente",
                "alert('Alguns itens do seu carrinho não possuem estoque suficiente. Sua compra não pôde ser processada.');", true);
            CarregarCarrinho();
            return;
        }

        // Processar a venda
        if (ProcessarVenda(carrinho))
        {
            // Limpar carrinho após venda bem-sucedida
            Session["Carrinho"] = null;

            // Redirecionar para página de confirmação
            Response.Redirect("CompraFinalizada.aspx");
        }
        else
        {
            // Mostrar mensagem de erro
            ScriptManager.RegisterStartupScript(this, this.GetType(), "erroProcessamento",
                "alert('Ocorreu um erro ao processar sua compra. Tente novamente.');", true);
        }
    }

    private bool VerificarEstoqueFinal(DataTable carrinho)
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            foreach (DataRow row in carrinho.Rows)
            {
                int idProduto = Convert.ToInt32(row["IdProduto"]);
                int quantidade = Convert.ToInt32(row["Quantidade"]);

                string query = "SELECT Estoque FROM Produtos WHERE IdProduto = @IdProduto";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IdProduto", idProduto);

                int estoque = Convert.ToInt32(command.ExecuteScalar());

                if (estoque < quantidade)
                {
                    return false; // Estoque insuficiente
                }
            }
        }

        return true;
    }

    private bool ProcessarVenda(DataTable carrinho)
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MinhaConexao"].ConnectionString;
        int idUsuario = Convert.ToInt32(Session["IdUsuario"]);

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // 1. Inserir a venda
                string insertVenda = @"
                    INSERT INTO Vendas (IdUsuario, DataVenda) 
                    VALUES (@IdUsuario, GETDATE());
                    SELECT SCOPE_IDENTITY();";

                SqlCommand commandVenda = new SqlCommand(insertVenda, connection, transaction);
                commandVenda.Parameters.AddWithValue("@IdUsuario", idUsuario);

                int idVenda = Convert.ToInt32(commandVenda.ExecuteScalar());

                // 2. Inserir os itens da venda e atualizar estoque
                foreach (DataRow row in carrinho.Rows)
                {
                    int idProduto = Convert.ToInt32(row["IdProduto"]);
                    int quantidade = Convert.ToInt32(row["Quantidade"]);
                    decimal precoUnitario = Convert.ToDecimal(row["Preco"]);

                    // Inserir item da venda
                    string insertItem = @"
                        INSERT INTO VendaItens (IdVenda, IdProduto, Quantidade, PrecoUnitario)
                        VALUES (@IdVenda, @IdProduto, @Quantidade, @PrecoUnitario)";

                    SqlCommand commandItem = new SqlCommand(insertItem, connection, transaction);
                    commandItem.Parameters.AddWithValue("@IdVenda", idVenda);
                    commandItem.Parameters.AddWithValue("@IdProduto", idProduto);
                    commandItem.Parameters.AddWithValue("@Quantidade", quantidade);
                    commandItem.Parameters.AddWithValue("@PrecoUnitario", precoUnitario);
                    commandItem.ExecuteNonQuery();

                    // Atualizar estoque do produto
                    string updateEstoque = @"
                        UPDATE Produtos 
                        SET Estoque = Estoque - @Quantidade 
                        WHERE IdProduto = @IdProduto";

                    SqlCommand commandEstoque = new SqlCommand(updateEstoque, connection, transaction);
                    commandEstoque.Parameters.AddWithValue("@Quantidade", quantidade);
                    commandEstoque.Parameters.AddWithValue("@IdProduto", idProduto);
                    commandEstoque.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                // Log do erro (você pode implementar um sistema de logging)
                System.Diagnostics.Debug.WriteLine("Erro ao processar venda: " + ex.Message);
                return false;
            }
        }
    }

    private void AtualizarContadorCarrinho()
    {
        // Atualizar o contador na master page via Session
        DataTable carrinho = Session["Carrinho"] as DataTable;
        int totalItens = 0;

        if (carrinho != null)
        {
            foreach (DataRow row in carrinho.Rows)
            {
                totalItens += Convert.ToInt32(row["Quantidade"]);
            }
        }

        Session["TotalItensCarrinho"] = totalItens;
    }

    // Método para formatar o preço
    public string FormatarPreco(object preco)
    {
        if (preco == null || preco == DBNull.Value) return "R$ 0,00";

        decimal valor;
        if (decimal.TryParse(preco.ToString(), out valor))
        {
            return string.Format("R$ {0:N2}", valor);
        }

        return "R$ 0,00";
    }

    // Método para obter a URL da imagem do produto
    public string ObterUrlImagem(object idProduto, object nomeProduto)
    {
        if (idProduto == null || nomeProduto == null)
            return "https://via.placeholder.com/300x200.png?text=Produto";

        string caminhoVirtual = $"~/Imagens/Produtos/{idProduto}.jpg";
        string caminhoFisico = Server.MapPath(caminhoVirtual);

        // Se existir a imagem, usa ela. Caso contrário, mostra o placeholder.
        if (System.IO.File.Exists(caminhoFisico))
            return ResolveUrl(caminhoVirtual);
        else
            return $"https://via.placeholder.com/300x200.png?text={Server.UrlEncode(nomeProduto.ToString())}";
    }
}