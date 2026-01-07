<%@ Page Title="Admin - Home" Language="C#" MasterPageFile="~/MasterAdmin.master" AutoEventWireup="true" CodeFile="HomeAdmin.aspx.cs" Inherits="HomeAdmin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .admin-menu {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            margin-top: 30px;
        }

        .card {
            border: 1px solid #ccc;
            border-radius: 8px;
            padding: 20px;
            text-align: center;
            background-color: #f9f9f9;
            transition: 0.3s;
        }

        .card h3 {
            margin-bottom: 10px;
        }

        .card *:focus {
            outline: none !important;
            box-shadow: none !important;
        }

        .card a {
            text-decoration: none !important;
            color: inherit !important;
        }

        .card a:hover {
            text-decoration: none !important;
            color: inherit !important;
        }

        .card .btn:focus {
            outline: none !important;
            box-shadow: none !important;
        }

        /* Estilo para os cards de resumo da dashboard */
        .dashboard-cards {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
            gap: 15px;
            margin-bottom: 30px;
        }

        .dashboard-card {
            color: #fff;
            border-radius: 8px;
            padding: 20px;
            text-align: center;
        }

        .bg-primary { background-color: #0d6efd; }
        .bg-success { background-color: #198754; }
        .bg-warning { background-color: #ffc107; color: #212529; }
        .bg-danger { background-color: #dc3545; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Dashboard</h1>

    <!-- Cards de resumo da dashboard -->
    <div class="dashboard-cards">
        <div class="dashboard-card bg-primary">
            <h5>Vendas Hoje</h5>
            <h3><asp:Literal ID="litVendasHoje" runat="server" Text="0"></asp:Literal></h3>
        </div>

        <div class="dashboard-card bg-success">
            <h5>Clientes Cadastrados</h5>
            <h3><asp:Literal ID="litClientes" runat="server" Text="0"></asp:Literal></h3>
        </div>

        <div class="dashboard-card bg-warning">
            <h5>Produtos Disponíveis</h5>
            <h3><asp:Literal ID="litProdutos" runat="server" Text="0"></asp:Literal></h3>
        </div>

        <div class="dashboard-card bg-danger">
            <h5>Valor Total do Dia</h5>
            <h3><asp:Literal ID="litVendasPendentes" runat="server" Text="0"></asp:Literal></h3>
        </div>
    </div>

    <h2>Painel Administrativo</h2>
    <p>Bem-vindo, administrador! Escolha uma opção abaixo:</p>

    <!-- Menu administrativo -->
    <div class="admin-menu">
        <div class="card">
            <h3>📂 Categorias</h3>
            <asp:Button ID="btnCategorias" runat="server" Text="Gerenciar Categorias" PostBackUrl="~/Categorias.aspx" />
        </div>

        <div class="card">
            <h3>🎮 Produtos</h3>
            <asp:Button ID="btnProdutos" runat="server" Text="Gerenciar Produtos" PostBackUrl="~/Jogos.aspx" />
        </div>

        <div class="card">
            <h3>👤 Clientes</h3>
            <asp:Button ID="btnClientes" runat="server" Text="Ver Clientes" PostBackUrl="~/Clientes.aspx" />
        </div>

        <div class="card">
            <h3>🛒 Vendas</h3>
            <asp:Button ID="btnVendas" runat="server" Text="Ver Vendas" PostBackUrl="~/Vendas.aspx" />
        </div>
    </div>
</asp:Content>
