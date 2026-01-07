<%@ Page Title="Compra Finalizada" Language="C#" MasterPageFile="~/MasterCliente.master" AutoEventWireup="true" CodeFile="CompraFinalizada.aspx.cs" Inherits="CompraFinalizada" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        .compra-sucesso {
            text-align: center;
            padding: 50px 20px;
        }
        
        .icone-sucesso {
            color: #28a745;
            font-size: 4rem;
            margin-bottom: 20px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="compra-sucesso">
        <div class="icone-sucesso">
            <i class="fas fa-check-circle"></i>
        </div>
        <h2>Compra Finalizada com Sucesso!</h2>
        <p>Obrigado por comprar conosco. Sua compra foi processada com sucesso.</p>
        <p>Você receberá um e-mail com os detalhes do seu pedido.</p>
        <div class="mt-4">
            <asp:Button ID="btnVoltarHome" runat="server" Text="Voltar à Loja" 
                CssClass="btn btn-primary" OnClick="btnVoltarHome_Click" />
            <asp:Button ID="btnVerHistorico" runat="server" Text="Ver Meus Pedidos" 
                CssClass="btn btn-outline-secondary ms-2" OnClick="btnVerHistorico_Click" />
        </div>
    </div>
</asp:Content>