<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Cadastro.aspx.cs" Inherits="Cadastro" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Cadastro - GameStore</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.2/css/all.min.css" rel="stylesheet" />

    <style>
        body {
            background: linear-gradient(135deg, #ffffff, #0d6efd);
            height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            font-family: 'Segoe UI', sans-serif;
        }

        .signup-card {
            width: 600px; /* largura maior que antes */
            max-width: 90%; /* para não extrapolar telas pequenas */
            margin: 0 auto; /* centraliza horizontalmente */
            border: none;
            border-radius: 15px;
            background-color: #ffffff;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.15);
            padding: 30px;
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }


        .signup-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 15px 40px rgba(0, 0, 0, 0.25);
        }

        .signup-header i {
            color: #0d6efd;
            font-size: 4rem;
        }

        .signup-header h3 {
            font-weight: 700;
            margin-top: 15px;
        }

        .signup-header p {
            color: #6c757d;
            font-size: 0.95rem;
        }

        .form-control:focus {
            border-color: #0d6efd;
            box-shadow: 0 0 0 0.25rem rgba(13, 110, 253, 0.25);
        }

        .btn-success {
            background-color: #0d6efd;
            border-color: #0d6efd;
            font-weight: 600;
        }

        .btn-success:hover {
            background-color: #0b5ed7;
            border-color: #0b5ed7;
        }

        .text-danger {
            font-size: 0.9rem;
        }

        .login-link {
            text-align: center;
            margin-top: 15px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="signup-card">
                <div class="signup-header text-center mb-4">
                    <i class="fas fa-user-plus"></i>
                    <h3>Criar Conta</h3>
                    <p>Preencha os dados para se cadastrar</p>
                </div>

                <div class="mb-3">
                    <label for="txtNome" class="form-label">Nome Completo</label>
                    <asp:TextBox ID="txtNome" runat="server" CssClass="form-control" 
                        Placeholder="Seu nome completo" required="true"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <label for="txtEmail" class="form-label">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" 
                        Placeholder="seu@email.com" TextMode="Email" required="true"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <label for="txtSenha" class="form-label">Senha</label>
                    <asp:TextBox ID="txtSenha" runat="server" CssClass="form-control" 
                        TextMode="Password" Placeholder="Mínimo 6 caracteres" required="true"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <label for="txtConfirmarSenha" class="form-label">Confirmar Senha</label>
                    <asp:TextBox ID="txtConfirmarSenha" runat="server" CssClass="form-control" 
                        TextMode="Password" Placeholder="Digite novamente sua senha" required="true"></asp:TextBox>
                </div>

                <asp:Button ID="btnCadastrar" runat="server" Text="Cadastrar" 
                    CssClass="btn btn-success w-100 py-2" OnClick="btnCadastrar_Click" />

                <div class="login-link">
                    <a href="Login.aspx">Já tem conta? Faça login</a>
                </div>

                <div class="mt-3">
                    <asp:Label ID="lblMensagem" runat="server" CssClass="text-danger d-block text-center"></asp:Label>
                </div>
            </div>
        </div>
    </form>
</body>
</html>