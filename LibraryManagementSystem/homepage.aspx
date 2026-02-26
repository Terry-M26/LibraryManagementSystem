<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="homepage.aspx.cs" Inherits="LibraryManagementSystem.homepage" %> 
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"> 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <!-- Hero Section - Simple Dark -->
    <section class="hero-section">
        <div class="container">
            <div class="hero-content">
                <h1>Welcome to <span style="color: var(--primary-light);">LibraryMS</span></h1>
                <p>Your modern digital library management solution. Browse books, manage your reading list, and discover new favorites.</p>
                <div class="d-flex gap-3 justify-content-center flex-wrap">
                    <a href="viewbooks.aspx" class="btn btn-primary btn-lg"><i class="fas fa-search me-2"></i>Browse Books</a>
                    <asp:HyperLink ID="btnJoinNow" runat="server" NavigateUrl="usersignup.aspx" CssClass="btn btn-outline-light btn-lg"><i class="fas fa-user-plus me-2"></i>Join Now</asp:HyperLink>
                </div>
            </div>
        </div>
    </section>

    <!-- Features Section - Colorful Cards -->
    <section class="section-padding">
        <div class="container">
            <div class="text-center mb-5">
                <h2>What We Offer</h2>
                <p class="text-muted">Discover the features that make LibraryMS your perfect reading companion</p>
            </div>
            <div class="row g-4">
                <div class="col-lg-4 col-md-6">
                    <div class="feature-card card-blue">
                        <div class="icon-wrapper">
                            <i class="fas fa-book"></i>
                        </div>
                        <h4>Vast Collection</h4>
                        <p>Access thousands of books across multiple genres, from classics to contemporary bestsellers.</p>
                    </div>
                </div>
                <div class="col-lg-4 col-md-6">
                    <div class="feature-card card-purple">
                        <div class="icon-wrapper">
                            <i class="fas fa-search"></i>
                        </div>
                        <h4>Easy Search</h4>
                        <p>Find your next read quickly with our powerful search and filtering system.</p>
                    </div>
                </div>
                <div class="col-lg-4 col-md-6">
                    <div class="feature-card card-green">
                        <div class="icon-wrapper">
                            <i class="fas fa-user-shield"></i>
                        </div>
                        <h4>Member Portal</h4>
                        <p>Track your borrowed books, manage returns, and view your reading history.</p>
                    </div>
                </div>
                <div class="col-lg-4 col-md-6">
                    <div class="feature-card card-orange">
                        <div class="icon-wrapper">
                            <i class="fas fa-clock"></i>
                        </div>
                        <h4>24/7 Access</h4>
                        <p>Browse and manage your library account anytime, anywhere with our online system.</p>
                    </div>
                </div>
                <div class="col-lg-4 col-md-6">
                    <div class="feature-card card-pink">
                        <div class="icon-wrapper">
                            <i class="fas fa-tags"></i>
                        </div>
                        <h4>Multiple Genres</h4>
                        <p>From Action to Slice of Life, find books in every genre that matches your taste.</p>
                    </div>
                </div>
                <div class="col-lg-4 col-md-6">
                    <div class="feature-card card-cyan">
                        <div class="icon-wrapper">
                            <i class="fas fa-headset"></i>
                        </div>
                        <h4>Admin Support</h4>
                        <p>Dedicated admin panel for efficient library management and member support.</p>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- CTA Section -->
    <section id="ctaSection" runat="server" class="cta-section">
        <div class="container">
            <h2 class="mb-3">Ready to Start Reading?</h2>
            <p class="text-muted mb-4">Join our community of book lovers today and get access to our entire collection.</p>
            <asp:HyperLink ID="btnGetStarted" runat="server" NavigateUrl="usersignup.aspx" CssClass="btn btn-primary btn-lg"><i class="fas fa-rocket me-2"></i>Get Started Free</asp:HyperLink>
        </div>
    </section>

</asp:Content>
