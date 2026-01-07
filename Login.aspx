<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login - GameStore</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Font Awesome CDN -->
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

        .login-card {
            width: 100%;
            max-width: 400px;
            border: none;
            border-radius: 15px;
            background-color: #ffffff;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.15);
            padding: 30px;
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }

        .login-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 15px 40px rgba(0, 0, 0, 0.25);
        }

        .login-header i {
            color: #0d6efd;
            font-size: 4rem; /* ícone grande */
        }

        .login-header h3 {
            font-weight: 700;
            margin-top: 15px;
        }

        .login-header p {
            color: #6c757d;
            font-size: 0.95rem;
        }

        .form-control:focus {
            border-color: #0d6efd;
            box-shadow: 0 0 0 0.25rem rgba(13, 110, 253, 0.25);
        }

        .btn-primary {
            background-color: #0d6efd;
            border-color: #0d6efd;
            font-weight: 600;
        }

        .btn-primary:hover {
            background-color: #0b5ed7;
            border-color: #0b5ed7;
        }

        .text-danger {
            font-size: 0.9rem;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="login-card">
                <div class="login-header text-center mb-4">
                    <i class="fas fa-gamepad"></i> <!-- ícone grande -->
                    <h3>GameStore</h3>
                    <p>Entre com suas credenciais para acessar sua conta</p>
                </div>

                <div class="mb-3">
                    <label for="txtEmail" class="form-label">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" 
                        Placeholder="Seu email" TextMode="Email" required="true"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <label for="txtSenha" class="form-label">Senha</label>
                    <asp:TextBox ID="txtSenha" runat="server" CssClass="form-control" 
                        TextMode="Password" Placeholder="Sua senha" required="true"></asp:TextBox>
                </div>

                <asp:Button ID="btnLogin" runat="server" Text="Entrar" 
                    CssClass="btn btn-primary w-100 py-2" OnClick="btnLogin_Click" />

                <div class="mt-3">
                    <asp:Label ID="lblMensagem" runat="server" CssClass="text-danger d-block text-center"></asp:Label>
                </div>
                <div class="mt-3 text-center">
                <span>Não possui uma conta? </span>
                <a href="Cadastro.aspx" class="fw-bold text-primary" style="text-decoration: none;">Cadastre-se aqui</a>
            </div>
            </div>
        </div>
    </form>
</body>
</html>
