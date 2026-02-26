<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="adminpublishermanagement.aspx.cs" Inherits="LibraryManagementSystem.WebForm6" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Admin Page Header -->
    <div class="admin-page-header">
        <div class="container-fluid px-4">
            <div class="d-flex justify-content-between align-items-center">
                <h2><i class="fas fa-building me-2"></i>Publisher Management</h2>
                <a href="homepage.aspx" class="btn btn-outline-light btn-sm"><i class="fas fa-home me-2"></i>Back to Home</a>
            </div>
        </div>
    </div>

    <div class="container-fluid px-4 pb-4">
        <div class="row g-4">
            <div class="col-lg-5">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0"><i class="fas fa-edit me-2"></i>Publisher Details</h5>
                    </div>
                    <div class="card-body">
                        <div class="entity-icon">
                            <i class="fas fa-building"></i>
                        </div>
                        
                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label><i class="fas fa-hashtag me-1"></i> Publisher ID</label>
                                <div class="input-group">
                                    <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="ID"></asp:TextBox>
                                    <asp:Button CssClass="btn btn-primary" ID="Button1" runat="server" Text="Go" />
                                </div>
                            </div>
                            <div class="col-md-8">
                                <label><i class="fas fa-building me-1"></i> Publisher Name</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Enter publisher name"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="row g-2">
                            <div class="col-4">
                                <asp:Button ID="Button2" CssClass="btn btn-success w-100" runat="server" Text="Add" OnClick="Button2_Click" />
                            </div>
                            <div class="col-4">
                                <asp:Button ID="Button3" CssClass="btn btn-warning w-100" runat="server" Text="Update" />
                            </div>
                            <div class="col-4">
                                <asp:Button ID="Button4" CssClass="btn btn-danger w-100" runat="server" Text="Delete" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="col-lg-7">
                <div class="card h-100">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0"><i class="fas fa-list me-2"></i>Publisher List</h5>
                        <span class="badge bg-primary">All Publishers</span>
                    </div>
                    <div class="card-body">
                        <div class="table-responsive">
                            <asp:GridView CssClass="table table-striped table-hover" ID="GridView1" runat="server" AutoGenerateColumns="False">
                                <Columns>
                                    <asp:BoundField DataField="publisher_id" HeaderText="ID" />
                                    <asp:BoundField DataField="publisher_name" HeaderText="Publisher Name" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
