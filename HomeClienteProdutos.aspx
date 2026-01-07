<%@ Page Title="Produtos" Language="C#" MasterPageFile="~/MasterCliente.master" AutoEventWireup="true" CodeFile="HomeClienteProdutos.aspx.cs" Inherits="HomeClienteProdutos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
        :root {
            --tema_cor_1: #32383e;
            --tema_cor_2: #f54f29;
            --tema_cor_3: #fff;
        }
        
        .card {
            transition: transform 0.3s, box-shadow 0.3s;
            border: 1px solid #e9ecef;
            margin-bottom: 20px;
        }
        
        .card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 20px rgba(0, 0, 0, 0.1);
        }
        
        .card img {
            height: 200px;
            object-fit: cover;
        }
        
        .card-title {
            color: var(--tema_cor_1);
            font-weight: 600;
        }
        
        .preco-destaque {
            color: var(--tema_cor_2);
            font-weight: bold;
            font-size: 1.2rem;
        }
        
        .btn-comprar {
            background-color: var(--tema_cor_1);
            border-color: var(--tema_cor_1);
            color: white;
            font-weight: 600;
        }
        
        .btn-comprar:hover {
            background-color: var(--tema_cor_2);
            border-color: var(--tema_cor_2);
        }
        
        .destaque-titulo {
            border-left: 4px solid var(--tema_cor_2);
            padding-left: 10px;
            margin-bottom: 20px;
            color: var(--tema_cor_1);
        }
        
        .badge-promocao {
            position: absolute;
            top: 10px;
            right: 10px;
            background-color: var(--tema_cor_2);
            color: white;
            padding: 5px 10px;
            border-radius: 4px;
            font-weight: bold;
            z-index: 1;
        }

        .filtros-ativos {
            background-color: #e9ecef;
            padding: 10px;
            border-radius: 5px;
            margin-bottom: 20px;
        }

        .filtro-tag {
            background-color: var(--tema_cor_2);
            color: white;
            padding: 2px 8px;
            border-radius: 12px;
            font-size: 0.8rem;
            margin-right: 5px;
        }
        .platform-header {
        background: linear-gradient(90deg, #0b5ed7, #0a58ca); /* Azul no estilo Steam */
        color: #fff;
        font-weight: bold;
        font-size: 14px;
        padding: 6px 12px;
        border-radius: 8px 8px 0 0; /* arredonda parte de cima */
        display: inline-block;
        margin-bottom: -5px; /* gruda melhor na imagem */
        }
    </style>

    <!-- Mostra filtros ativos -->
    <div class="filtros-ativos" id="divFiltrosAtivos" runat="server" visible="false">
        <strong>Filtros aplicados:</strong>
        <asp:Literal ID="litFiltrosAtivos" runat="server"></asp:Literal>
        <asp:LinkButton ID="btnLimparTodosFiltros" runat="server" CssClass="btn btn-sm btn-outline-secondary ms-2" OnClick="btnLimparTodosFiltros_Click">
            Limpar Todos
        </asp:LinkButton>
    </div>

    <h3 class="destaque-titulo">
        <asp:Literal ID="litTitulo" runat="server" Text="Todos os Produtos"></asp:Literal>
        <small class="text-muted fs-6">
            (<asp:Literal ID="litTotalProdutos" runat="server" Text="0"></asp:Literal> produtos encontrados)
        </small>
    </h3>

    <div class="row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4">
        <asp:Repeater ID="rptProdutos" runat="server">
            <ItemTemplate>
                <div class="col">
                    <div class="card h-100">
                     <div class="platform-header">
                         <%# Eval("NomePlataforma") %>
                        </div>
                        <img src='<%# ObterUrlImagem(Eval("IdProduto"), Eval("NomeProduto")) %>' class="card-img-top" alt='<%# Eval("NomeProduto") %>'>
                        <div class="card-body">
                            <h5 class="card-title"><%# Eval("NomeProduto") %></h5>
                            <p class="card-text">
                                <%# Eval("NomePlataforma").ToString() == "PC" ? "STEAM" : Eval("NomePlataforma") %>
                                <%# Eval("Generos") != null ? " | " + Eval("Generos") : "" %>
                            </p>
                            <p class="card-text">
                                <%# Eval("NomeDesenvolvedor") != null ? "Desenvolvedor: " + Eval("NomeDesenvolvedor") + "<br/>" : "" %>
                                <%# Eval("NomePublicadora") != null ? "Publicadora: " + Eval("NomePublicadora") + "<br/>" : "" %>
                                <%# Eval("NomeClassificacao") != null ? "Classificação: " + Eval("NomeClassificacao") : "" %>
                            </p>
                            <div class="d-flex justify-content-between align-items-center">
                                <p class="preco-destaque mb-0"><%# FormatarPreco(Eval("Preco")) %></p>
                            </div>
                            <div class="mt-3">
                                <asp:LinkButton ID="btnComprar" runat="server" 
                                    CommandArgument='<%# Eval("IdProduto") %>' 
                                    OnCommand="btnComprar_Command"
                                    CssClass="btn btn-comprar w-100">
                                    🛒 Comprar
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- Paginação -->
    <div class="d-flex justify-content-center mt-4" id="divPaginacao" runat="server" visible="false">
        <asp:LinkButton ID="btnAnterior" runat="server" CssClass="btn btn-outline-primary me-2" OnClick="btnAnterior_Click">← Anterior</asp:LinkButton>
        <span class="align-self-center mx-3">Página <asp:Literal ID="litPaginaAtual" runat="server"></asp:Literal></span>
        <asp:LinkButton ID="btnProximo" runat="server" CssClass="btn btn-outline-primary ms-2" OnClick="btnProximo_Click">Próximo →</asp:LinkButton>
    </div>
</asp:Content>