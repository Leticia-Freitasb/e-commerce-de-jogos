<%@ Page Title="Carrinho" Language="C#" MasterPageFile="~/MasterCliente.master" AutoEventWireup="true" CodeFile="Carrinho.aspx.cs" Inherits="Carrinho" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        .carrinho-vazio {
            text-align: center;
            padding: 50px;
            color: #6c757d;
        }
        
        .item-carrinho {
            border-bottom: 1px solid #e9ecef;
            padding: 15px 0;
        }
        
        .preco-item {
            font-weight: bold;
            color: var(--tema_cor_2);
        }
        
        .quantidade-control {
            width: 70px;
            text-align: center;
        }
        
        .resumo-compra {
            background-color: #f8f9fa;
            border-radius: 8px;
            padding: 20px;
            margin-top: 20px;
        }
        
        .btn-remover {
            color: #dc3545;
            background: none;
            border: none;
            cursor: pointer;
        }
        
        .btn-remover:hover {
            color: #c82333;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2 class="destaque-titulo">Meu Carrinho</h2>
    
    <asp:Panel ID="pnlCarrinhoVazio" runat="server" Visible="true" CssClass="carrinho-vazio">
        <i class="fas fa-shopping-cart fa-3x mb-3"></i>
        <h4>Seu carrinho está vazio</h4>
        <p>Adicione alguns produtos incríveis ao seu carrinho!</p>
        <asp:Button ID="btnContinuarComprando" runat="server" Text="Continuar Comprando" 
            CssClass="btn btn-primary" OnClick="btnContinuarComprando_Click" />
    </asp:Panel>
    
    <asp:Panel ID="pnlCarrinhoItens" runat="server" Visible="false">
        <div class="row">
            <div class="col-md-8">
                <asp:Repeater ID="rptCarrinho" runat="server" OnItemCommand="rptCarrinho_ItemCommand">
                    <ItemTemplate>
                        <div class="item-carrinho">
                            <div class="row align-items-center">
                                <div class="col-md-2">
                                    <img src='<%# ObterUrlImagem(Eval("IdProduto"), Eval("NomeProduto")) %>' 
                                         class="img-fluid" alt='<%# Eval("NomeProduto") %>'>
                                </div>
                                <div class="col-md-4">
                                    <h5><%# Eval("NomeProduto") %></h5>
                                    <p class="text-muted"><%# Eval("Plataforma") %></p>
                                </div>
                                <div class="col-md-2">
                                    <span class="preco-item"><%# FormatarPreco(Eval("Preco")) %></span>
                                </div>
                                <div class="col-md-2">
                                    <asp:TextBox ID="txtQuantidade" runat="server" 
                                        Text='<%# Eval("Quantidade") %>' 
                                        TextMode="Number" 
                                        CssClass="form-control quantidade-control"
                                        min="1" max="99"></asp:TextBox>
                                </div>
                                <div class="col-md-2 text-end">
                                    <asp:LinkButton ID="btnAtualizar" runat="server" 
                                        CommandName="Atualizar" 
                                        CommandArgument='<%# Eval("IdProduto") %>'
                                        CssClass="btn btn-sm btn-outline-primary me-2"
                                        ToolTip="Atualizar quantidade">
                                        <i class="fas fa-sync-alt"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnRemover" runat="server" 
                                        CommandName="Remover" 
                                        CommandArgument='<%# Eval("IdProduto") %>'
                                        CssClass="btn btn-sm btn-danger"
                                        ToolTip="Remover item">
                                        <i class="fas fa-trash"></i>
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            
            <div class="col-md-4">
                <div class="resumo-compra">
                    <h4>Resumo do Pedido</h4>
                    <div class="d-flex justify-content-between mb-2">
                        <span>Subtotal:</span>
                        <span><asp:Literal ID="litSubtotal" runat="server"></asp:Literal></span>
                    </div>
                    <div class="d-flex justify-content-between mb-2">
                        <span>Frete:</span>
                        <span>Grátis</span>
                    </div>
                    <hr>
                    <div class="d-flex justify-content-between mb-3">
                        <strong>Total:</strong>
                        <strong><asp:Literal ID="litTotal" runat="server"></asp:Literal></strong>
                    </div>
                    <asp:Button ID="btnFinalizarCompra" runat="server" 
                        Text="Finalizar Compra" 
                        CssClass="btn btn-success w-100"
                        OnClick="btnFinalizarCompra_Click" />
                    <asp:Button ID="btnContinuarComprando2" runat="server" 
                        Text="Continuar Comprando" 
                        CssClass="btn btn-outline-primary w-100 mt-2"
                        OnClick="btnContinuarComprando_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>