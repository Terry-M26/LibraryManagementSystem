<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="viewbooks.aspx.cs" Inherits="LibraryManagementSystem.WebForm2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .book-card {
            background: var(--bg-card);
            border: 1px solid rgba(255, 255, 255, 0.1);
            border-radius: var(--radius-lg);
            padding: 1.5rem;
            margin-bottom: 1rem;
            box-shadow: var(--shadow);
            transition: var(--transition);
            border-left: 4px solid var(--card-blue);
        }
        .book-card:hover {
            transform: translateX(5px);
            box-shadow: var(--shadow-md);
            border-color: rgba(255, 255, 255, 0.15);
        }
        .book-title {
            color: var(--text-primary);
            font-size: 1.4rem;
            font-weight: 600;
            margin-bottom: 0.75rem;
        }
        .book-title i {
            color: var(--card-blue);
        }
        .book-meta {
            display: flex;
            flex-wrap: wrap;
            gap: 1rem;
            margin-bottom: 0.5rem;
        }
        .book-meta-item {
            display: inline-flex;
            align-items: center;
            gap: 0.25rem;
            font-size: 0.9rem;
            color: var(--text-secondary);
        }
        .book-meta-item i {
            color: var(--card-purple);
        }
        .book-meta-item strong {
            color: var(--text-primary);
        }
        .book-description {
            color: var(--text-muted);
            font-style: italic;
            font-size: 0.9rem;
            margin-top: 0.75rem;
            padding-top: 0.75rem;
            border-top: 1px solid rgba(255, 255, 255, 0.1);
        }
        .book-id-badge {
            background: var(--primary);
            color: var(--white);
            padding: 0.25rem 0.75rem;
            border-radius: var(--radius);
            font-size: 0.8rem;
            font-weight: 600;
        }
        .search-section {
            background: var(--bg-card);
            border: 1px solid rgba(255, 255, 255, 0.1);
            border-radius: var(--radius-lg);
            padding: 1.5rem;
            box-shadow: var(--shadow);
            margin-bottom: 2rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="section-padding">
        <div class="container">
            <!-- Page Header -->
            <div class="text-center mb-4">
                <h2><i class="fas fa-books me-2"></i>Browse Our Collection</h2>
                <p class="text-muted">Discover your next favorite read from our extensive library</p>
            </div>
            
            <!-- Search Section -->
            <div class="search-section">
                <div class="row g-3 align-items-end">
                    <div class="col-md-8">
                        <label class="mb-2"><i class="fas fa-search me-2"></i>Search Books</label>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control form-control-lg" Placeholder="Search by title, author, or genre..." OnTextChanged="txtSearch_TextChanged" AutoPostBack="True"></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="btn btn-primary btn-lg w-100" />
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnShowAll" runat="server" Text="Show All" OnClick="btnShowAll_Click" CssClass="btn btn-outline-secondary btn-lg w-100" />
                    </div>
                </div>
            </div>

            <asp:Panel ID="Panel1" runat="server" CssClass="alert alert-success" Visible="False">
                <i class="fas fa-check-circle me-2"></i>
                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
            </asp:Panel>
            
            <!-- Books List -->
            <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                ConnectionString="<%$ ConnectionStrings:con %>" 
                SelectCommand="SELECT * FROM [book_master_tbl]">
            </asp:SqlDataSource>
            
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
                DataKeyNames="book_id" DataSourceID="SqlDataSource1" 
                CssClass="w-100" GridLines="None" ShowHeader="False">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <div class="book-card">
                                <div class="d-flex justify-content-between align-items-start mb-2">
                                    <h4 class="book-title mb-0">
                                        <i class="fas fa-book me-2"></i>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Eval("book_name") %>'></asp:Label>
                                    </h4>
                                    <span class="book-id-badge">ID: <%# Eval("book_id") %></span>
                                </div>
                                
                                <div class="book-meta">
                                    <span class="book-meta-item">
                                        <i class="fas fa-pen-fancy"></i>
                                        <strong><asp:Label ID="Label2" runat="server" Text='<%# Eval("author_name") %>'></asp:Label></strong>
                                    </span>
                                    <span class="book-meta-item">
                                        <i class="fas fa-theater-masks"></i>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Eval("genre") %>'></asp:Label>
                                    </span>
                                    <span class="book-meta-item">
                                        <i class="fas fa-globe"></i>
                                        <asp:Label ID="Label4" runat="server" Text='<%# Eval("language") %>'></asp:Label>
                                    </span>
                                </div>
                                
                                <div class="book-meta">
                                    <span class="book-meta-item">
                                        <i class="fas fa-building"></i>
                                        <asp:Label ID="Label5" runat="server" Text='<%# Eval("publisher_name") %>'></asp:Label>
                                    </span>
                                    <span class="book-meta-item">
                                        <i class="fas fa-file-alt"></i>
                                        <asp:Label ID="Label7" runat="server" Text='<%# Eval("no_of_pages") %>'></asp:Label> pages
                                    </span>
                                    <span class="book-meta-item">
                                        <i class="fas fa-bookmark"></i>
                                        Edition: <asp:Label ID="Label8" runat="server" Text='<%# Eval("edition") %>'></asp:Label>
                                    </span>
                                    <span class="book-meta-item">
                                        <i class="fas fa-tag"></i>
                                        $<asp:Label ID="Label9" runat="server" Text='<%# Eval("book_cost") %>'></asp:Label>
                                    </span>
                                </div>
                                
                                <div class="book-description">
                                    <i class="fas fa-quote-left me-1"></i>
                                    <asp:Label ID="Label12" runat="server" Text='<%# Eval("book_description") %>'></asp:Label>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <!-- Back to Home Link -->
            <div class="text-center mt-4">
                <a href="homepage.aspx" class="back-link"><i class="fas fa-arrow-left me-2"></i>Back to Home</a>
            </div>
        </div>
    </div>
</asp:Content>
