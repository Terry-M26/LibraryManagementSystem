<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="adminlogin.aspx.cs" Inherits="LibraryManagementSystem.adminlogin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="auth-container">
        <div class="auth-card card">
            <div class="card-body">
                <div class="auth-icon" style="background: var(--danger);">
                    <i class="fas fa-user-shield"></i>
                </div>
                <h3>Admin Portal</h3>
                <p class="text-muted text-center mb-4">Secure access for administrators only.</p>
                
                <div class="form-group">
                    <label><i class="fas fa-user-cog me-2"></i>Admin ID</label>
                    <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Enter admin ID"></asp:TextBox>
                </div>
                
                <div class="form-group">
                    <label><i class="fas fa-lock me-2"></i>Password</label>
                    <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Enter password" TextMode="Password"></asp:TextBox>
                </div>
                
                <div class="form-group mt-4">
                    <asp:Button CssClass="btn btn-danger btn-lg w-100" ID="Button1" runat="server" Text="Access Dashboard" OnClick="Button1_Click" />
                </div>
                
                <hr class="my-4" />
                
                <div class="text-center">
                    <a href="homepage.aspx" class="back-link"><i class="fas fa-arrow-left me-2"></i>Back to Home</a>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
