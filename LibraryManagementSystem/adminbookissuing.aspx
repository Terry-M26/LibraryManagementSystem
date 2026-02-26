<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="adminbookissuing.aspx.cs" Inherits="LibraryManagementSystem.adminbookissuing" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Admin Page Header -->
    <div class="admin-page-header">
        <div class="container-fluid px-4">
            <div class="d-flex justify-content-between align-items-center">
                <h2><i class="fas fa-hand-holding me-2"></i>Book Issuing</h2>
                <a href="homepage.aspx" class="btn btn-outline-light btn-sm"><i class="fas fa-home me-2"></i>Back to Home</a>
            </div>
        </div>
    </div>

    <div class="container-fluid px-4 pb-4">
        <div class="row g-4">
            <div class="col-lg-5">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0"><i class="fas fa-clipboard-check me-2"></i>Issue a Book</h5>
                    </div>
                    <div class="card-body">
                        <div class="entity-icon">
                            <i class="fas fa-hand-holding"></i>
                        </div>
                        
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label><i class="fas fa-user me-1"></i> Member ID</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Enter member ID"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label><i class="fas fa-book me-1"></i> Book ID</label>
                                <div class="input-group">
                                    <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Book ID"></asp:TextBox>
                                    <asp:Button CssClass="btn btn-primary" ID="Button1" runat="server" Text="Go" />
                                </div>
                            </div>
                        </div>
                        
                        <div class="row mb-4">
                            <div class="col-md-6">
                                <label><i class="fas fa-calendar-plus me-1"></i> Start Date</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox5" runat="server" placeholder="Start Date" TextMode="Date"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label><i class="fas fa-calendar-check me-1"></i> End Date</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox6" runat="server" placeholder="End Date" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="d-grid">
                            <asp:Button ID="Button2" CssClass="btn btn-success btn-lg" runat="server" Text="Issue Book" OnClick="Button2_Click" />
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="col-lg-7">
                <div class="card h-100">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0"><i class="fas fa-list me-2"></i>Issued Books</h5>
                        <span class="badge bg-success">Active Issues</span>
                    </div>
                    <div class="card-body">
                        <div class="table-responsive">
                            <asp:GridView CssClass="table table-striped table-hover" ID="GridView1" runat="server"></asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>