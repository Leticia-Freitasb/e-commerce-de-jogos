<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Categorias.aspx.cs" Inherits="Categorias" MasterPageFile="~/MasterAdmin.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Gerenciar Categorias</h2>

    <!-- =================== CLASSIFICAÇÃO =================== -->
    <fieldset>
        <legend>Classificação Etária</legend>
        <asp:TextBox ID="txtClassificacao" runat="server" placeholder="Nome da Classificação"></asp:TextBox>
        <asp:Button ID="btnAddClassificacao" runat="server" Text="Adicionar" OnClick="btnAddClassificacao_Click" />
        <asp:GridView ID="GridViewClassificacao" runat="server" AutoGenerateColumns="False" DataKeyNames="IdClassificacao"
            OnRowEditing="GridViewClassificacao_RowEditing"
            OnRowCancelingEdit="GridViewClassificacao_RowCancelingEdit"
            OnRowUpdating="GridViewClassificacao_RowUpdating"
            OnRowDeleting="GridViewClassificacao_RowDeleting">
            <Columns>
                <asp:BoundField DataField="IdClassificacao" HeaderText="ID" ReadOnly="True" />
                <asp:BoundField DataField="NomeClassificacao" HeaderText="Classificação" />
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>
    </fieldset>

    <!-- =================== DESENVOLVEDORES =================== -->
    <fieldset>
        <legend>Desenvolvedores</legend>
        <asp:TextBox ID="txtDesenvolvedor" runat="server" placeholder="Nome do Desenvolvedor"></asp:TextBox>
        <asp:Button ID="btnAddDesenvolvedor" runat="server" Text="Adicionar" OnClick="btnAddDesenvolvedor_Click" />
        <asp:GridView ID="GridViewDesenvolvedor" runat="server" AutoGenerateColumns="False" DataKeyNames="IdDesenvolvedor"
            OnRowEditing="GridViewDesenvolvedor_RowEditing"
            OnRowCancelingEdit="GridViewDesenvolvedor_RowCancelingEdit"
            OnRowUpdating="GridViewDesenvolvedor_RowUpdating"
            OnRowDeleting="GridViewDesenvolvedor_RowDeleting">
            <Columns>
                <asp:BoundField DataField="IdDesenvolvedor" HeaderText="ID" ReadOnly="True" />
                <asp:BoundField DataField="NomeDesenvolvedor" HeaderText="Desenvolvedor" />
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>
    </fieldset>

    <!-- =================== PUBLICADORAS =================== -->
    <fieldset>
        <legend>Publicadoras</legend>
        <asp:TextBox ID="txtPublicadora" runat="server" placeholder="Nome da Publicadora"></asp:TextBox>
        <asp:Button ID="btnAddPublicadora" runat="server" Text="Adicionar" OnClick="btnAddPublicadora_Click" />
        <asp:GridView ID="GridViewPublicadora" runat="server" AutoGenerateColumns="False" DataKeyNames="IdPublicadora"
            OnRowEditing="GridViewPublicadora_RowEditing"
            OnRowCancelingEdit="GridViewPublicadora_RowCancelingEdit"
            OnRowUpdating="GridViewPublicadora_RowUpdating"
            OnRowDeleting="GridViewPublicadora_RowDeleting">
            <Columns>
                <asp:BoundField DataField="IdPublicadora" HeaderText="ID" ReadOnly="True" />
                <asp:BoundField DataField="NomePublicadora" HeaderText="Publicadora" />
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>
    </fieldset>

    <!-- =================== GÊNEROS =================== -->
    <fieldset>
        <legend>Gêneros</legend>
        <asp:TextBox ID="txtGenero" runat="server" placeholder="Nome do Gênero"></asp:TextBox>
        <asp:Button ID="btnAddGenero" runat="server" Text="Adicionar" OnClick="btnAddGenero_Click" />
        <asp:GridView ID="GridViewGenero" runat="server" AutoGenerateColumns="False" DataKeyNames="IdGenero"
            OnRowEditing="GridViewGenero_RowEditing"
            OnRowCancelingEdit="GridViewGenero_RowCancelingEdit"
            OnRowUpdating="GridViewGenero_RowUpdating"
            OnRowDeleting="GridViewGenero_RowDeleting">
            <Columns>
                <asp:BoundField DataField="IdGenero" HeaderText="ID" ReadOnly="True" />
                <asp:BoundField DataField="NomeGenero" HeaderText="Gênero" />
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>
    </fieldset>

    <!-- =================== PLATAFORMAS =================== -->
    <fieldset>
        <legend>Plataformas</legend>
        <asp:TextBox ID="txtPlataforma" runat="server" placeholder="Nome da Plataforma"></asp:TextBox>
        <asp:Button ID="btnAddPlataforma" runat="server" Text="Adicionar" OnClick="btnAddPlataforma_Click" />
        <asp:GridView ID="GridViewPlataforma" runat="server" AutoGenerateColumns="False" DataKeyNames="IdPlataforma"
            OnRowEditing="GridViewPlataforma_RowEditing"
            OnRowCancelingEdit="GridViewPlataforma_RowCancelingEdit"
            OnRowUpdating="GridViewPlataforma_RowUpdating"
            OnRowDeleting="GridViewPlataforma_RowDeleting">
            <Columns>
                <asp:BoundField DataField="IdPlataforma" HeaderText="ID" ReadOnly="True" />
                <asp:BoundField DataField="NomePlataforma" HeaderText="Plataforma" />
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>
    </fieldset>

</asp:Content>
