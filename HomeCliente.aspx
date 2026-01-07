<%@ Page Title="Início" Language="C#" MasterPageFile="~/MasterCliente.master" AutoEventWireup="true" CodeFile="HomeCliente.aspx.cs" Inherits="HomeCliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Banner Principal/Carrossel -->
    <div id="carouselHome" class="carousel slide mb-5" data-bs-ride="carousel">
        <div class="carousel-indicators">
            <button type="button" data-bs-target="#carouselHome" data-bs-slide-to="0" class="active"></button>
            <button type="button" data-bs-target="#carouselHome" data-bs-slide-to="1"></button>
            <button type="button" data-bs-target="#carouselHome" data-bs-slide-to="2"></button>
        </div>
        <div class="carousel-inner rounded">
            <div class="carousel-item active">
                <img src="Imagens\Banner\jogos.png" class="d-block mx-auto" style="max-width: 400px;" alt="Promoções de Jogos">
                <div class="carousel-caption d-none d-md-block">
                </div>
            </div>
            <div class="carousel-item">
                <img src="Imagens\Banner\compra.png" class="d-block mx-auto" style="max-width: 400px;" alt="Lançamentos 2025">
                <div class="carousel-caption d-none d-md-block">
                </div>
            </div>
            <div class="carousel-item">
                <img src="Imagens\Banner\giftcard.png" class="d-block mx-auto" style="max-width: 400px;" alt="Gift Cards">
                <div class="carousel-caption d-none d-md-block">
                </div>
            </div>
        </div>
        <button class="carousel-control-prev" type="button" data-bs-target="#carouselHome" data-bs-slide="prev">
            <span class="carousel-control-prev-icon"></span>
            <span class="visually-hidden">Anterior</span>
        </button>
        <button class="carousel-control-next" type="button" data-bs-target="#carouselHome" data-bs-slide="next">
            <span class="carousel-control-next-icon"></span>
            <span class="visually-hidden">Próximo</span>
        </button>
    </div>

    <!-- Área de Produtos -->
    <div class="row">
        <div class="col-12">
            <h2 class="destaque-titulo">🎮 Jogos em Destaque</h2>
            
            <div class="row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4">
                <asp:Repeater ID="rptProdutosDestaque" runat="server">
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
                                        <%# Eval("NomePlataforma").ToString() == "PC" ? "Steam" : Eval("NomePlataforma") %>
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

            <!-- Seção de Gift Cards -->
            <h2 class="destaque-titulo mt-5">🎁 Gift Cards em Destaque</h2>
            
            <div class="row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4">
                <asp:Repeater ID="rptGiftCardsDestaque" runat="server">
                    <ItemTemplate>
                        <div class="col">
                            <div class="card h-100">
                                <img src='<%# ObterUrlImagem(Eval("IdProduto"), Eval("NomeProduto")) %>' 
                                 class="card-img-top" 
                                 alt='<%# Eval("NomeProduto") %>' 
                                 style="object-fit: cover; width: 100%; height: 250px;">
                                <div class="card-body">
                                    <h5 class="card-title"><%# Eval("NomeProduto") %></h5>
                                    <p class="card-text"><%# Eval("NomePlataforma") %></p>
                                    <p class="preco-destaque"><%# FormatarPreco(Eval("Preco")) %></p>
                                    <div class="mt-3">
                                        <asp:LinkButton ID="btnComprarGiftCard" runat="server" 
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
        </div>
    </div>
</asp:Content>