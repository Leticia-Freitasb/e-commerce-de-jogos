<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Clientes.aspx.cs" Inherits="Clientes" MasterPageFile="~/MasterAdmin.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Clientes Cadastrados</h2>

    <asp:GridView ID="GridViewClientes" runat="server" AutoGenerateColumns="False"
        DataSourceID="SqlDataSourceClientes" AllowPaging="True" AllowSorting="True">
        <Columns>
            <asp:BoundField DataField="IdUsuario" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="Nome" HeaderText="Nome" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
        </Columns>
    </asp:GridView>

    <asp:SqlDataSource ID="SqlDataSourceClientes" runat="server"
        ConnectionString="<%$ ConnectionStrings:MinhaConexao %>"
        SelectCommand="SELECT IdUsuario, Nome, Email FROM Usuarios WHERE Perfil='Cliente'">
    </asp:SqlDataSource>

</asp:Content>
