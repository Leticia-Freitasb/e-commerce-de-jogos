<%@ Page Title="Gerenciar Produtos" Language="C#" MasterPageFile="~/MasterAdmin.master"
    AutoEventWireup="true" CodeFile="Jogos.aspx.cs" Inherits="Jogos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Gerenciamento de Produtos</h2>

    <!-- Formulário de Jogos -->
    <asp:Panel ID="pnlJogos" runat="server" CssClass="form-section">
        <h3>Cadastrar / Editar Jogos</h3>
        
        <asp:HiddenField ID="hfEditId" runat="server" Value="0" />

        <asp:Label Text="Nome do Jogo:" runat="server" AssociatedControlID="txtNomeJogo" />
        <asp:TextBox ID="txtNomeJogo" runat="server" />
        <asp:RequiredFieldValidator ID="rfvNomeJogo" runat="server" ControlToValidate="txtNomeJogo" 
            ErrorMessage="Nome do jogo é obrigatório" Display="Dynamic" ForeColor="Red" ValidationGroup="Jogo" />
        <br />

        <asp:Label Text="Preço:" runat="server" AssociatedControlID="txtPrecoJogo" />
        <asp:TextBox ID="txtPrecoJogo" runat="server" />
        <asp:RequiredFieldValidator ID="rfvPrecoJogo" runat="server" ControlToValidate="txtPrecoJogo" 
            ErrorMessage="Preço é obrigatório" Display="Dynamic" ForeColor="Red" ValidationGroup="Jogo" />
        <asp:CompareValidator ID="cvPrecoJogo" runat="server" ControlToValidate="txtPrecoJogo" 
            ErrorMessage="Preço deve ser um número válido" Operator="DataTypeCheck" Type="Double" 
            Display="Dynamic" ForeColor="Red" ValidationGroup="Jogo" />
        <br />

        <asp:Label Text="Estoque:" runat="server" AssociatedControlID="txtEstoqueJogo" />
        <asp:TextBox ID="txtEstoqueJogo" runat="server" />
        <asp:RequiredFieldValidator ID="rfvEstoqueJogo" runat="server" ControlToValidate="txtEstoqueJogo" 
            ErrorMessage="Estoque é obrigatório" Display="Dynamic" ForeColor="Red" ValidationGroup="Jogo" />
        <asp:CompareValidator ID="cvEstoqueJogo" runat="server" ControlToValidate="txtEstoqueJogo" 
            ErrorMessage="Estoque deve ser um número inteiro" Operator="DataTypeCheck" Type="Integer" 
            Display="Dynamic" ForeColor="Red" ValidationGroup="Jogo" />
        <br />

        <asp:Label Text="Classificação:" runat="server" AssociatedControlID="ddlClassificacao" />
        <asp:DropDownList ID="ddlClassificacao" runat="server" />
        <asp:RequiredFieldValidator ID="rfvClassificacao" runat="server" ControlToValidate="ddlClassificacao" 
            ErrorMessage="Classificação é obrigatória" Display="Dynamic" ForeColor="Red" InitialValue="" ValidationGroup="Jogo" />
        <br />

        <asp:Label Text="Desenvolvedor:" runat="server" AssociatedControlID="ddlDesenvolvedor" />
        <asp:DropDownList ID="ddlDesenvolvedor" runat="server" />
        <asp:RequiredFieldValidator ID="rfvDesenvolvedor" runat="server" ControlToValidate="ddlDesenvolvedor" 
            ErrorMessage="Desenvolvedor é obrigatório" Display="Dynamic" ForeColor="Red" InitialValue="" ValidationGroup="Jogo" />
        <br />

        <asp:Label Text="Publicadora:" runat="server" AssociatedControlID="ddlPublicadora" />
        <asp:DropDownList ID="ddlPublicadora" runat="server" />
        <asp:RequiredFieldValidator ID="rfvPublicadora" runat="server" ControlToValidate="ddlPublicadora" 
            ErrorMessage="Publicadora é obrigatória" Display="Dynamic" ForeColor="Red" InitialValue="" ValidationGroup="Jogo" />
        <br />

        <asp:Label Text="Plataforma:" runat="server" AssociatedControlID="ddlPlataformaJogo" />
        <asp:DropDownList ID="ddlPlataformaJogo" runat="server" />
        <asp:RequiredFieldValidator ID="rfvPlataformaJogo" runat="server" ControlToValidate="ddlPlataformaJogo" 
            ErrorMessage="Plataforma é obrigatória" Display="Dynamic" ForeColor="Red" InitialValue="" ValidationGroup="Jogo" />
        <br />

        <asp:Label Text="Gêneros:" runat="server" AssociatedControlID="cblGeneros" />
        <asp:CheckBoxList ID="cblGeneros" runat="server" RepeatDirection="Horizontal" RepeatColumns="3" />
        <asp:CustomValidator ID="cvGeneros" runat="server" ErrorMessage="Selecione pelo menos um gênero" 
            OnServerValidate="cvGeneros_ServerValidate" Display="Dynamic" ForeColor="Red" ValidationGroup="Jogo" 
            CssClass="error-message" />
        <br />

        <asp:Button ID="btnSalvarJogo" runat="server" Text="Salvar Jogo" OnClick="btnSalvarJogo_Click" ValidationGroup="Jogo" />
        <asp:Button ID="btnCancelarEdicao" runat="server" Text="Cancelar" OnClick="btnCancelarEdicao_Click" Visible="false" CausesValidation="false" />
    </asp:Panel>

    <hr />

    <!-- Formulário de Gift Cards -->
    <asp:Panel ID="pnlGiftCards" runat="server" CssClass="form-section">
        <h3>Cadastrar / Editar Gift Cards</h3>

        <asp:Label Text="Nome do Gift Card:" runat="server" AssociatedControlID="txtNomeGiftCard" />
        <asp:TextBox ID="txtNomeGiftCard" runat="server" />
        <asp:RequiredFieldValidator ID="rfvNomeGiftCard" runat="server" ControlToValidate="txtNomeGiftCard" 
            ErrorMessage="Nome do gift card é obrigatório" Display="Dynamic" ForeColor="Red" ValidationGroup="GiftCard" />
        <br />

        <asp:Label Text="Valor:" runat="server" AssociatedControlID="txtValorGiftCard" />
        <asp:TextBox ID="txtValorGiftCard" runat="server" />
        <asp:RequiredFieldValidator ID="rfvValorGiftCard" runat="server" ControlToValidate="txtValorGiftCard" 
            ErrorMessage="Valor é obrigatório" Display="Dynamic" ForeColor="Red" ValidationGroup="GiftCard" />
        <asp:CompareValidator ID="cvValorGiftCard" runat="server" ControlToValidate="txtValorGiftCard" 
            ErrorMessage="Valor deve ser um número válido" Operator="DataTypeCheck" Type="Double" 
            Display="Dynamic" ForeColor="Red" ValidationGroup="GiftCard" />
        <br />

        <asp:Label Text="Plataforma:" runat="server" AssociatedControlID="ddlPlataformaGift" />
        <asp:DropDownList ID="ddlPlataformaGift" runat="server" />
        <asp:RequiredFieldValidator ID="rfvPlataformaGift" runat="server" ControlToValidate="ddlPlataformaGift" 
            ErrorMessage="Plataforma é obrigatória" Display="Dynamic" ForeColor="Red" InitialValue="" ValidationGroup="GiftCard" />
        <br />

        <asp:Label Text="Estoque:" runat="server" AssociatedControlID="txtEstoqueGiftCard" />
        <asp:TextBox ID="txtEstoqueGiftCard" runat="server" />
        <asp:RequiredFieldValidator ID="rfvEstoqueGiftCard" runat="server" ControlToValidate="txtEstoqueGiftCard" 
            ErrorMessage="Estoque é obrigatório" Display="Dynamic" ForeColor="Red" ValidationGroup="GiftCard" />
        <asp:CompareValidator ID="cvEstoqueGiftCard" runat="server" ControlToValidate="txtEstoqueGiftCard" 
            ErrorMessage="Estoque deve ser um número inteiro" Operator="DataTypeCheck" Type="Integer" 
            Display="Dynamic" ForeColor="Red" ValidationGroup="GiftCard" />
        <br />

        <asp:Button ID="btnSalvarGiftCard" runat="server" Text="Salvar Gift Card" OnClick="btnSalvarGiftCard_Click" ValidationGroup="GiftCard" />
    </asp:Panel>

    <hr />

    <!-- GridView para Jogos -->
    <h3>Lista de Jogos</h3>
    <asp:GridView ID="gvJogos" runat="server" AutoGenerateColumns="False" DataKeyNames="IdProduto"
        CssClass="table" OnRowEditing="gvJogos_RowEditing" OnRowUpdating="gvJogos_RowUpdating"
        OnRowCancelingEdit="gvJogos_RowCancelingEdit" OnRowDeleting="gvJogos_RowDeleting"
        OnRowDataBound="gvJogos_RowDataBound">
        <Columns>
            <asp:BoundField DataField="IdProduto" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="NomeProduto" HeaderText="Nome" />
            <asp:BoundField DataField="Preco" HeaderText="Preço" DataFormatString="{0:C}" />
            <asp:BoundField DataField="Estoque" HeaderText="Estoque" />
            <asp:BoundField DataField="NomePlataforma" HeaderText="Plataforma" />
            <asp:BoundField DataField="NomeClassificacao" HeaderText="Classificação" />
            <asp:BoundField DataField="NomeDesenvolvedor" HeaderText="Desenvolvedor" />
            <asp:BoundField DataField="NomePublicadora" HeaderText="Publicadora" />
            <asp:BoundField DataField="Ativo" HeaderText="Status" DataFormatString="{0:Ativo;Inativo;Indefinido}" />

            <asp:TemplateField HeaderText="Gêneros">
                <ItemTemplate>
                    <asp:Label ID="lblGeneros" runat="server" Text='<%# Eval("Generos") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Ações">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" Text="Editar" CssClass="btn btn-primary btn-sm" CausesValidation="false" />
                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" Text="Excluir" CssClass="btn btn-danger btn-sm" 
                        OnClientClick="return confirm('Tem certeza que deseja excluir este jogo?');" CausesValidation="false" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <br />

    <!-- GridView para Gift Cards -->
    <h3>Lista de Gift Cards</h3>
    <asp:GridView ID="gvGiftCards" runat="server" AutoGenerateColumns="False" DataKeyNames="IdProduto"
        CssClass="table" OnRowEditing="gvGiftCards_RowEditing" OnRowUpdating="gvGiftCards_RowUpdating"
        OnRowCancelingEdit="gvGiftCards_RowCancelingEdit" OnRowDeleting="gvGiftCards_RowDeleting">
        <Columns>
            <asp:BoundField DataField="IdProduto" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="NomeProduto" HeaderText="Nome" />
            <asp:BoundField DataField="Preco" HeaderText="Valor" DataFormatString="{0:C}" />
            <asp:BoundField DataField="Estoque" HeaderText="Estoque" />
            <asp:BoundField DataField="NomePlataforma" HeaderText="Plataforma" />
            <asp:BoundField DataField="Ativo" HeaderText="Status" DataFormatString="{0:Ativo;Inativo;Indefinido}" />
            <asp:TemplateField HeaderText="Ações">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" Text="Editar" CssClass="btn btn-primary btn-sm" CausesValidation="false" />
                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" Text="Excluir" CssClass="btn btn-danger btn-sm" 
                        OnClientClick="return confirm('Tem certeza que deseja excluir este gift card?');" CausesValidation="false" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <style>
        .error-message {
            font-weight: bold;
            padding: 5px;
            background-color: #ffeeee;
            border: 1px solid #ffcccc;
            border-radius: 4px;
            display: inline-block;
            margin-top: 5px;
        }
    </style>
</asp:Content>