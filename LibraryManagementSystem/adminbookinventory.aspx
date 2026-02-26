<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="adminbookinventory.aspx.cs" Inherits="LibraryManagementSystem.adminbookinventory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Admin Page Header -->
    <div class="admin-page-header">
        <div class="container-fluid px-4">
            <div class="d-flex justify-content-between align-items-center">
                <h2><i class="fas fa-boxes me-2"></i>Book Inventory Management</h2>
                <a href="homepage.aspx" class="btn btn-outline-light btn-sm"><i class="fas fa-home me-2"></i>Back to Home</a>
            </div>
        </div>
    </div>

    <div class="container-fluid px-4 pb-4">
        <div class="row g-4">
            <!-- Book Details Form (Left Column) -->
            <div class="col-lg-5">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0"><i class="fas fa-edit me-2"></i>Book Details</h5>
                    </div>
                    <div class="card-body">
                        <!-- Search by ID -->
                        <div class="form-section-title"><i class="fas fa-search me-1"></i> Quick Search</div>
                        <div class="row mb-4">
                            <div class="col-md-4">
                                <label><i class="fas fa-hashtag me-1"></i> Book ID</label>
                                <div class="input-group">
                                    <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="ID"></asp:TextBox>
                                    <asp:Button CssClass="btn btn-primary" ID="Button4" runat="server" Text="Go" OnClick="Button4_Click" />
                                </div>
                            </div>
                            <div class="col-md-8">
                                <label><i class="fas fa-book me-1"></i> Book Name</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox2" runat="server" placeholder="Enter book name"></asp:TextBox>
                            </div>
                        </div>
                        
                        <!-- Book Information -->
                        <div class="form-section-title"><i class="fas fa-info-circle me-1"></i> Book Information</div>
                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label><i class="fas fa-globe me-1"></i> Language</label>
                                <asp:DropDownList CssClass="form-control form-select" ID="DropDownList1" runat="server">
                                    <asp:ListItem Text="English" Value="English" />
                                    <asp:ListItem Text="French" Value="French" />
                                    <asp:ListItem Text="Japanese" Value="Japanese" />
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label><i class="fas fa-pen-fancy me-1"></i> Author</label>
                                <asp:DropDownList CssClass="form-control form-select" ID="DropDownList3" runat="server">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label><i class="fas fa-theater-masks me-1"></i> Genre</label>
                                <asp:ListBox CssClass="form-control form-select" ID="ListBox1" runat="server" SelectionMode="Multiple" Rows="3">
                                    <asp:ListItem Text="Action" Value="Action" />
                                    <asp:ListItem Text="Adventure" Value="Adventure" />
                                    <asp:ListItem Text="Slice of Life" Value="Slice of Life" />
                                    <asp:ListItem Text="Isekai" Value="Isekai" />
                                </asp:ListBox>
                            </div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label><i class="fas fa-building me-1"></i> Publisher</label>
                                <asp:DropDownList CssClass="form-control form-select" ID="DropDownList2" runat="server">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label><i class="fas fa-calendar me-1"></i> Publish Date</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox3" runat="server" placeholder="Date" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        
                        <!-- Pricing & Details -->
                        <div class="form-section-title"><i class="fas fa-tag me-1"></i> Pricing & Details</div>
                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label><i class="fas fa-bookmark me-1"></i> Edition</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox9" runat="server" placeholder="Edition"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label><i class="fas fa-dollar-sign me-1"></i> Cost</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox10" runat="server" placeholder="Price" TextMode="Number"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label><i class="fas fa-file-alt me-1"></i> Pages</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox11" runat="server" placeholder="Pages" TextMode="Number"></asp:TextBox>
                            </div>
                        </div>
                        
                        <!-- Stock Information -->
                        <div class="form-section-title"><i class="fas fa-warehouse me-1"></i> Stock Information</div>
                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label><i class="fas fa-cubes me-1"></i> Actual Stock</label>
                                <asp:TextBox CssClass="form-control" ID="TextBox4" runat="server" placeholder="Total" TextMode="Number"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label><i class="fas fa-box me-1"></i> Current Stock</label>
                                <asp:TextBox CssClass="form-control bg-light" ID="TextBox5" runat="server" placeholder="Available" TextMode="Number" ReadOnly="True"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label><i class="fas fa-hand-holding me-1"></i> Issued</label>
                                <asp:TextBox CssClass="form-control bg-light" ID="TextBox7" runat="server" placeholder="Issued" TextMode="Number" ReadOnly="True"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="mb-4">
                            <label><i class="fas fa-align-left me-1"></i> Description</label>
                            <asp:TextBox CssClass="form-control" ID="TextBox6" runat="server" placeholder="Enter book description..." TextMode="MultiLine" Rows="2"></asp:TextBox>
                        </div>
                        
                        <!-- Action Buttons -->
                        <div class="row g-2">
                            <div class="col-4">
                                <asp:Button ID="Button1" CssClass="btn btn-success w-100" runat="server" Text="Add Book" OnClick="Button1_Click"/>
                            </div>
                            <div class="col-4">
                                <asp:Button ID="Button3" CssClass="btn btn-warning w-100" runat="server" Text="Update" OnClick="Button3_Click"/>
                            </div>
                            <div class="col-4">
                                <asp:Button ID="Button2" CssClass="btn btn-danger w-100" runat="server" Text="Delete" OnClick="Button2_Click"/>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Book Inventory List (Right Column) -->
            <div class="col-lg-7">
                <div class="card h-100">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0"><i class="fas fa-list me-2"></i>Inventory List</h5>
                        <span class="badge bg-primary">All Books</span>
                    </div>
                    <div class="card-body">
                        <div class="table-responsive" style="max-height: 600px; overflow-y: auto;">
                            <asp:GridView CssClass="table table-striped table-hover" ID="GridView1" runat="server"></asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
