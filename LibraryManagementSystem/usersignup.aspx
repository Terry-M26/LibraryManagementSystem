<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="usersignup.aspx.cs" Inherits="WebApplication3.usersignup" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="section-padding">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-lg-8 col-md-10">
                    <div class="card">
                        <div class="card-header text-center">
                            <h4 class="mb-0"><i class="fas fa-user-plus me-2"></i>Create Your Account</h4>
                        </div>
                        <div class="card-body p-4">
                            <p class="text-muted text-center mb-4">Join our library community and start exploring thousands of books today.</p>
                            
                            <h6 class="text-primary mb-3"><i class="fas fa-user me-2"></i>Personal Information</h6>
                            <div class="row mb-3">
                                <div class="col-md-6">
                                    <label><i class="fas fa-signature me-1"></i> Full Name</label>
                                    <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Enter your full name"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label><i class="fas fa-calendar me-1"></i> Date of Birth</label>
                                    <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Date of Birth" TextMode="Date"></asp:TextBox>
                                </div>
                            </div>
                            
                            <div class="row mb-3">
                                <div class="col-md-6">
                                    <label><i class="fas fa-phone me-1"></i> Contact No</label>
                                    <asp:TextBox CssClass="form-control" ID="TextBox3" runat="server" placeholder="Enter phone number" TextMode="Number"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label><i class="fas fa-envelope me-1"></i> Email ID</label>
                                    <asp:TextBox CssClass="form-control" ID="TextBox4" runat="server" placeholder="Enter email address" TextMode="Email"></asp:TextBox>
                                </div>
                            </div>
                            
                            <h6 class="text-primary mb-3 mt-4"><i class="fas fa-map-marker-alt me-2"></i>Address Details</h6>
                            <div class="row mb-3">
                                <div class="col-md-6">
                                    <label><i class="fas fa-city me-1"></i> City</label>
                                    <asp:TextBox CssClass="form-control" ID="TextBox6" runat="server" placeholder="Enter city"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label><i class="fas fa-mail-bulk me-1"></i> Pincode</label>
                                    <asp:TextBox CssClass="form-control" ID="TextBox7" runat="server" placeholder="Enter pincode" TextMode="Number"></asp:TextBox>
                                </div>
                            </div>
                            
                            <div class="row mb-3">
                                <div class="col-12">
                                    <label><i class="fas fa-home me-1"></i> Full Address</label>
                                    <asp:TextBox CssClass="form-control" ID="TextBox5" runat="server" placeholder="Enter your complete address" TextMode="MultiLine" Rows="2"></asp:TextBox>
                                </div>
                            </div>
                            
                            <h6 class="text-primary mb-3 mt-4"><i class="fas fa-key me-2"></i>Account Credentials</h6>
                            <div class="row mb-4">
                                <div class="col-md-6">
                                    <label><i class="fas fa-id-card me-1"></i> Member ID</label>
                                    <asp:TextBox CssClass="form-control" ID="TextBox8" runat="server" placeholder="Choose a member ID"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label><i class="fas fa-lock me-1"></i> Password</label>
                                    <asp:TextBox CssClass="form-control" ID="TextBox9" runat="server" placeholder="Create a password" TextMode="Password"></asp:TextBox>
                                </div>
                            </div>
                            
                            <div class="d-grid gap-2">
                                <asp:Button CssClass="btn btn-primary btn-lg" ID="Button1" runat="server" Text="Create Account" OnClick="Button1_Click" />
                            </div>
                            
                            <asp:Label ID="lblMessage" runat="server" CssClass="text-info d-block text-center mt-3"></asp:Label>
                            
                            <hr class="my-4" />
                            
                            <div class="text-center">
                                <p class="text-muted mb-2">Already have an account?</p>
                                <a href="userlogin.aspx" class="btn btn-outline-success"><i class="fas fa-sign-in-alt me-2"></i>Login Instead</a>
                            </div>
                            
                            <div class="text-center mt-4">
                                <a href="homepage.aspx" class="back-link"><i class="fas fa-arrow-left me-2"></i>Back to Home</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
