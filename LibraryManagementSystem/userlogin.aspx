<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="userlogin.aspx.cs" Inherits="WebApplication3.userlogin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="auth-container">
        <div class="auth-card card">
            <div class="card-body">
                <div class="auth-icon">
                    <i class="fas fa-user"></i>
                </div>
                <h3>Member Login</h3>
                <p class="text-muted text-center mb-4">Welcome back! Please enter your credentials.</p>
                
                <div class="form-group">
                    <label><i class="fas fa-id-card me-2"></i>Member ID</label>
                    <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Enter your member ID"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label><i class="fas fa-lock me-2"></i>Password</label>
                    <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Enter your password" TextMode="Password"></asp:TextBox>
                </div>
                
                <div class="form-group mt-4">
                    <asp:Button CssClass="btn btn-success btn-block btn-lg w-100" ID="Button1" runat="server" Text="Login" OnClick="Button1_Click" />
                </div>
                
                <div class="form-group">
                    <a href="usersignup.aspx" class="btn btn-outline-primary btn-block btn-lg w-100">
                        <i class="fas fa-user-plus me-2"></i>Create Account
                    </a>
                </div>
                
                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger d-block text-center mt-3"></asp:Label>
                
                <hr class="my-4" />
                
                <div class="text-center">
                    <a href="homepage.aspx" class="back-link"><i class="fas fa-arrow-left me-2"></i>Back to Home</a>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
