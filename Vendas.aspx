<%@ Page Title="Vendas" Language="C#" MasterPageFile="~/MasterAdmin.master" AutoEventWireup="true" CodeFile="Vendas.aspx.cs" Inherits="Vendas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        .card-venda {
            border: 1px solid #e9ecef;
            border-radius: 8px;
            margin-bottom: 15px;
            transition: all 0.3s ease;
        }
        
        .card-venda:hover {
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
        }
        
        .venda-header {
            background-color: #f8f9fa;
            padding: 15px;
            border-bottom: 1px solid #e9ecef;
            cursor: pointer;
        }
        
        .venda-detalhes {
            padding: 15px;
            display: none;
        }
        
        .table-itens {
            background-color: #f8f9fa;
        }
        
        .table-itens th {
            background-color: #e9ecef;
        }
        
        .filtros {
            background-color: #f8f9fa;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        
        .total-venda {
            font-weight: bold;
            color: var(--tema_cor_2);
            font-size: 1.1rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="d-flex justify-content-between flex-wrap flex-md-nowrap align-items-center pt-3 pb-2 mb-3 border-bottom">
        <h1 class="h2"><i class="fas fa-shopping-cart me-2"></i>Relatório de Vendas</h1>
    </div>

    <!-- Filtros -->
    <div class="filtros">
        <div class="row">
            <div class="col-md-3">
                <label for="txtDataInicio" class="form-label">Data Início</label>
                <asp:TextBox ID="txtDataInicio" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label for="txtDataFim" class="form-label">Data Fim</label>
                <asp:TextBox ID="txtDataFim" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label for="ddlStatus" class="form-label">Cliente</label>
                <asp:TextBox ID="txtCliente" runat="server" CssClass="form-control" placeholder="Nome do cliente"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label class="form-label">&nbsp;</label>
                <div>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-primary" OnClick="btnFiltrar_Click" />
                    <asp:Button ID="btnLimpar" runat="server" Text="Limpar" CssClass="btn btn-outline-secondary" OnClick="btnLimpar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Resumo -->
    <div class="row mb-4">
        <div class="col-md-3">
            <div class="card text-white bg-primary">
                <div class="card-body">
                    <h5 class="card-title">Total de Vendas</h5>
                    <h3><asp:Literal ID="litTotalVendas" runat="server" Text="0"></asp:Literal></h3>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-success">
                <div class="card-body">
                    <h5 class="card-title">Valor Total</h5>
                    <h3><asp:Literal ID="litValorTotal" runat="server" Text="R$ 0,00"></asp:Literal></h3>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-info">
                <div class="card-body">
                    <h5 class="card-title">Produtos Vendidos</h5>
                    <h3><asp:Literal ID="litTotalProdutos" runat="server" Text="0"></asp:Literal></h3>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-warning">
                <div class="card-body">
                    <h5 class="card-title">Ticket Médio</h5>
                    <h3><asp:Literal ID="litTicketMedio" runat="server" Text="R$ 0,00"></asp:Literal></h3>
                </div>
            </div>
        </div>
    </div>

    <!-- Lista de Vendas -->
    <div class="content-area">
        <asp:Panel ID="pnlNenhumaVenda" runat="server" Visible="false" CssClass="text-center py-5">
            <i class="fas fa-shopping-cart fa-3x text-muted mb-3"></i>
            <h4>Nenhuma venda encontrada</h4>
            <p class="text-muted">Não há vendas no período selecionado.</p>
        </asp:Panel>

        <asp:Repeater ID="rptVendas" runat="server" OnItemDataBound="rptVendas_ItemDataBound">
            <ItemTemplate>
                <div class="card-venda">
                    <div class="venda-header" onclick="toggleDetalhes(<%# Eval("IdVenda") %>)">
                        <div class="row align-items-center">
                            <div class="col-md-2">
                                <strong>Venda #<%# Eval("IdVenda") %></strong>
                            </div>
                            <div class="col-md-3">
                                <i class="fas fa-calendar me-1"></i>
                                <%# FormatDateTime(Eval("DataVenda")) %>
                            </div>
                            <div class="col-md-3">
                                <i class="fas fa-user me-1"></i>
                                <%# Eval("NomeCliente") %>
                            </div>
                            <div class="col-md-2">
                                <span class="badge bg-primary badge-venda"><%# Eval("TotalItens") %> itens</span>
                            </div>
                            <div class="col-md-2 text-end total-venda">
                                <%# FormatCurrency(Eval("TotalVenda")) %>
                            </div>
                        </div>
                    </div>
                    
                    <div id="detalhes-<%# Eval("IdVenda") %>" class="venda-detalhes">
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <h6>Informações do Cliente</h6>
                                <p class="mb-1"><strong>Nome:</strong> <%# Eval("NomeCliente") %></p>
                                <p class="mb-1"><strong>Email:</strong> <%# Eval("EmailCliente") %></p>
                            </div>
                            <div class="col-md-6">
                                <h6>Informações da Venda</h6>
                                <p class="mb-1"><strong>Data:</strong> <%# FormatDateTimeDetailed(Eval("DataVenda")) %></p>
                                <p class="mb-1"><strong>Total de Itens:</strong> <%# Eval("TotalItens") %></p>
                                <p class="mb-1"><strong>Valor Total:</strong> <span class="total-venda"><%# FormatCurrency(Eval("TotalVenda")) %></span></p>
                            </div>
                        </div>
                        
                        <h6>Itens da Venda</h6>
                        <div class="table-responsive">
                            <asp:Repeater ID="rptItensVenda" runat="server">
                                <HeaderTemplate>
                                    <table class="table table-bordered table-itens">
                                        <thead>
                                            <tr>
                                                <th>Produto</th>
                                                <th>Plataforma</th>
                                                <th>Quantidade</th>
                                                <th>Preço Unitário</th>
                                                <th>Subtotal</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("NomeProduto") %></td>
                                        <td><%# Eval("NomePlataforma") %></td>
                                        <td><%# Eval("Quantidade") %></td>
                                        <td><%# FormatCurrency(Eval("PrecoUnitario")) %></td>
                                        <td><%# FormatCurrency(Eval("Subtotal")) %></td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                        </tbody>
                                    </table>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <!-- Paginação -->
        <div class="d-flex justify-content-between align-items-center mt-4">
            <div>
                <span>Mostrando <asp:Literal ID="litVendasExibidas" runat="server"></asp:Literal> de <asp:Literal ID="litTotalRegistros" runat="server"></asp:Literal> vendas</span>
            </div>
            <div>
                <asp:Button ID="btnAnterior" runat="server" Text="← Anterior" CssClass="btn btn-outline-primary btn-sm" OnClick="btnAnterior_Click" Enabled="false" />
                <span class="mx-2">Página <asp:Literal ID="litPaginaAtual" runat="server"></asp:Literal></span>
                <asp:Button ID="btnProximo" runat="server" Text="Próximo →" CssClass="btn btn-outline-primary btn-sm" OnClick="btnProximo_Click" Enabled="false" />
            </div>
        </div>
    </div>

    <script>
        function toggleDetalhes(idVenda) {
            var detalhes = document.getElementById('detalhes-' + idVenda);
            if (detalhes.style.display === 'none') {
                detalhes.style.display = 'block';
            } else {
                detalhes.style.display = 'none';
            }
        }
        
        // Expandir/retrair todos
        function expandirTodos() {
            document.querySelectorAll('.venda-detalhes').forEach(function(detalhes) {
                detalhes.style.display = 'block';
            });
        }
        
        function retrairTodos() {
            document.querySelectorAll('.venda-detalhes').forEach(function(detalhes) {
                detalhes.style.display = 'none';
            });
        }
    </script>
</asp:Content>