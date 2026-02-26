<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="adminusermanagement.aspx.cs" Inherits="WebApplication3.adminmembermanagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $(".table").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable();
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <!-- Admin Page Header -->
    <div class="admin-page-header">
        <div class="container-fluid px-4">
            <div class="d-flex justify-content-between align-items-center">
                <h2><i class="fas fa-users-cog me-2"></i>Member Management</h2>
                <a href="homepage.aspx" class="btn btn-outline-light btn-sm"><i class="fas fa-home me-2"></i>Back to Home</a>
            </div>
        </div>
    </div>

    <div class="container-fluid px-4 pb-4">
        <div class="row g-4">
            <!-- Member Details Section -->
            <div class="col-lg-4">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0"><i class="fas fa-user-edit me-2"></i>Member Details</h5>
                    </div>
                    <div class="card-body">
                        <div class="member-avatar">
                            <i class="fas fa-user"></i>
                        </div>
                        
                        <div class="form-group">
                            <label><i class="fas fa-id-card me-1"></i> Member ID</label>
                            <div class="input-group">
                                <asp:TextBox CssClass="form-control" ID="TextBox1" runat="server" placeholder="Enter member ID"></asp:TextBox>
                                <asp:LinkButton CssClass="btn btn-primary" ID="LinkButton4" runat="server" OnClick="LinkButton4_Click">
                                    <i class="fas fa-search"></i> Search
                                </asp:LinkButton>
                            </div>
                        </div>
                        
                        <hr class="my-3" />
                        
                        <div class="form-group">
                            <label><i class="fas fa-user me-1"></i> Full Name</label>
                            <asp:TextBox CssClass="form-control bg-light" ID="TextBox2" runat="server" placeholder="Full Name" ReadOnly="True"></asp:TextBox>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label><i class="fas fa-birthday-cake me-1"></i> DOB</label>
                                    <asp:TextBox CssClass="form-control bg-light" ID="TextBox8" runat="server" placeholder="DOB" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label><i class="fas fa-phone me-1"></i> Contact</label>
                                    <asp:TextBox CssClass="form-control bg-light" ID="TextBox3" runat="server" placeholder="Contact No" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <label><i class="fas fa-envelope me-1"></i> Email</label>
                            <asp:TextBox CssClass="form-control bg-light" ID="TextBox4" runat="server" placeholder="Email ID" ReadOnly="True"></asp:TextBox>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label><i class="fas fa-city me-1"></i> City</label>
                                    <asp:TextBox CssClass="form-control bg-light" ID="TextBox10" runat="server" placeholder="City" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label><i class="fas fa-mail-bulk me-1"></i> Pin Code</label>
                                    <asp:TextBox CssClass="form-control bg-light" ID="TextBox11" runat="server" placeholder="Pin Code" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <label><i class="fas fa-map-marker-alt me-1"></i> Address</label>
                            <asp:TextBox CssClass="form-control bg-light" ID="TextBox6" runat="server" placeholder="Full Postal Address" TextMode="MultiLine" Rows="2" ReadOnly="True"></asp:TextBox>
                        </div>
                        
                        <div class="d-grid mt-4">
                            <asp:Button CssClass="btn btn-danger" ID="Button2" runat="server" Text="Delete Member" OnClick="Button2_Click" />
                        </div>
                    </div>
                </div>
            </div>
            
            <!-- Member List Section -->
            <div class="col-lg-8">
                <div class="card h-100">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0"><i class="fas fa-list me-2"></i>All Members</h5>
                        <span class="badge bg-primary">Registered Users</span>
                    </div>
                    <div class="card-body">
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:con %>" SelectCommand="SELECT * FROM [member_master_tbl]"></asp:SqlDataSource>
                        <div class="table-responsive">
                            <asp:GridView CssClass="table table-striped table-hover" ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="member_id" DataSourceID="SqlDataSource1">
                                <Columns>
                                    <asp:BoundField DataField="member_id" HeaderText="ID" ReadOnly="True" SortExpression="member_id" />
                                    <asp:BoundField DataField="full_name" HeaderText="Name" SortExpression="full_name" />
                                    <asp:BoundField DataField="contact_no" HeaderText="Contact" SortExpression="contact_no" />
                                    <asp:BoundField DataField="email" HeaderText="Email" SortExpression="email" />
                                    <asp:BoundField DataField="city" HeaderText="City" SortExpression="city" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
