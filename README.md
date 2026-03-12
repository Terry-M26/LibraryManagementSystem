# LibraryMS — Library Management System

A modern, full-featured library management system. Originally built with **ASP.NET Web Forms** (.NET Framework 4.7.2) and later migrated to **ASP.NET Core 8 Razor Pages** for modern deployment and maintainability. LibraryMS provides a clean dark-themed UI for both members and administrators to manage books, authors, publishers, and book issuing operations.

## Projects
- `/LibraryManagementSystem` — Original Web Forms version (.NET Framework 4.7.2)
- `/LibraryManagementSystemRazor` — Migrated ASP.NET Core 8 Razor Pages version

### [Live Demo](https://terry-m26.github.io/LibraryManagementSystem/)

![HomePage](screenshots/HomePage.png)

---

## Features

### Public Access
- **Browse Books** — Search and filter the entire book catalog by title, author, genre, or publisher
- **Member Sign Up** — Register with personal details and create a member account
- **Member Login** — Secure authentication for library members

### Admin Panel
- **Book Inventory Management** — Add, update, and delete books with details including language, genre, author, publisher, edition, cost, page count, stock levels, and descriptions
- **Author Management** — Full CRUD operations for managing authors
- **Publisher Management** — Full CRUD operations for managing publishers
- **Book Issuing** — Issue books to members with start and due dates, and track all active issues
- **Member Management** — View, search, and delete registered members

### Security
- **Password Hashing** — User and admin passwords are hashed using SHA256 with a random salt before storage
- **Parameterized SQL Queries** — All database queries use parameterized commands to prevent SQL injection
- **Sanitized Error Messages** — Internal exception details are never exposed to end users
- **Role-Based Access Control** — Session-based authentication with separate admin and user roles

---

## Screenshots

### Home Page
![HomePage](screenshots/HomePage.png)

### Browse Books
![Browse Books](screenshots/Browse%20Books.png)

### Member Sign Up
![Sign Up](screenshots/Sign%20Up.png)

### Book Inventory Management (Admin)
![Book Inventory Management](screenshots/Book%20inventory%20Management.png)

### Author Management (Admin)
![Admin Author Management](screenshots/Admin%20Author%20Management.png)

### Book Issuing (Admin)
![Book Issuing](screenshots/Book%20issuing.png)

### Member Management (Admin)
![Member Management](screenshots/Member%20Management.png)

---

## Tech Stack

### Original (Web Forms)
| Layer        | Technology                          |
|--------------|-------------------------------------|
| **Frontend** | ASP.NET Web Forms, Bootstrap 5, Font Awesome, jQuery, DataTables |
| **Backend**  | C# (.NET Framework 4.7.2)          |
| **Database** | Microsoft SQL Server (SQL Express)  |
| **Styling**  | Custom CSS with dark theme, Google Fonts (Inter) |

### Migrated (ASP.NET Core)
| Layer        | Technology                          |
|--------------|-------------------------------------|
| **Frontend** | ASP.NET Core Razor Pages, Bootstrap 5, Font Awesome, jQuery, DataTables |
| **Backend**  | C# (.NET 8)                         |
| **Database** | Microsoft SQL Server (SQL Express)  |
| **Styling**  | Custom CSS with dark theme, Google Fonts (Inter) |

## Migration Highlights
- ✅ **Framework**: ASP.NET Web Forms → ASP.NET Core 8 Razor Pages
- ✅ **Database**: Same SQL Server database (no changes needed)
- ✅ **Authentication**: Session-based auth preserved
- ✅ **UI**: Dark theme + Bootstrap 5 + DataTables maintained
- ✅ **Features**: All CRUD operations, book issuing, user management
- ✅ **Security**: Password hashing, parameterized queries, role-based access control

---

## Project Structure

```
LibraryManagementSystem/
├── screenshots/                    # Application screenshots
├── LibraryManagementSystem/        # Main web application
│   ├── css/                        # Custom stylesheets
│   ├── bootstrap/                  # Bootstrap assets
│   ├── datatables/                 # DataTables plugin
│   ├── fontawesome/                # Font Awesome icons
│   ├── Properties/                 # Assembly info
│   ├── Site1.Master                # Master page (layout, navbar, footer)
│   ├── homepage.aspx               # Landing page
│   ├── viewbooks.aspx              # Public book browsing
│   ├── userlogin.aspx              # Member login
│   ├── usersignup.aspx             # Member registration
│   ├── adminlogin.aspx             # Admin login
│   ├── adminbookinventory.aspx     # Book CRUD management
│   ├── adminauthormanagement.aspx  # Author CRUD management
│   ├── adminpublishermanagement.aspx # Publisher CRUD management
│   ├── adminbookissuing.aspx       # Book issuing to members
│   ├── adminusermanagement.aspx    # Member management
│   ├── PasswordHelper.cs           # SHA256 password hashing utility
│   ├── Web.config                  # App configuration & connection string
│   └── packages.config             # NuGet packages
├── LibraryManagementSystem.sln     # Visual Studio solution file
└── .gitignore
```

---

## Getting Started

### Prerequisites

- **Visual Studio 2022** (with ASP.NET and web development workload)
- **SQL Server Express** (LocalDB or full instance)
- **.NET 8 SDK** (for Razor Pages version)
- **.NET Framework 4.7.2** (for Web Forms version)

### Database Setup

1. Open SQL Server Management Studio (SSMS)
2. Create a new database named `LibraryManagementSystemDb`
3. Create the following tables:

```sql
-- Admin login table
CREATE TABLE admin_login_tbl (
    username NVARCHAR(50) PRIMARY KEY,
    password NVARCHAR(200) NOT NULL
);

-- Member table
CREATE TABLE member_master_tbl (
    member_id NVARCHAR(50) PRIMARY KEY,
    full_name NVARCHAR(100) NOT NULL,
    dob NVARCHAR(20),
    contact_no NVARCHAR(20),
    email NVARCHAR(100),
    city NVARCHAR(50),
    pincode NVARCHAR(10),
    full_address NVARCHAR(200),
    password NVARCHAR(200) NOT NULL
);

-- Author table
CREATE TABLE author_master_tbl (
    author_id NVARCHAR(50) PRIMARY KEY,
    author_name NVARCHAR(100) NOT NULL
);

-- Publisher table
CREATE TABLE publisher_master_tbl (
    publisher_id NVARCHAR(50) PRIMARY KEY,
    publisher_name NVARCHAR(100) NOT NULL
);

-- Book table
CREATE TABLE book_master_tbl (
    book_id NVARCHAR(50) PRIMARY KEY,
    book_name NVARCHAR(200) NOT NULL,
    genre NVARCHAR(200),
    author_name NVARCHAR(100),
    publisher_name NVARCHAR(100),
    language NVARCHAR(50),
    edition NVARCHAR(20),
    book_cost NVARCHAR(20),
    no_of_pages NVARCHAR(10),
    book_description NVARCHAR(500),
    publish_date NVARCHAR(20),
    actual_stock INT DEFAULT 0,
    current_stock INT DEFAULT 0,
    issued_books INT DEFAULT 0
);

-- Book issuing table
CREATE TABLE book_issue_tbl (
    member_id NVARCHAR(50),
    book_id NVARCHAR(50),
    issue_date DATETIME,
    due_date DATETIME
);
```

4. Insert an admin account (the password will need to be a hashed value generated by the `PasswordHelper` class):

```sql
-- You can temporarily register via code or use the PasswordHelper to generate a hash
INSERT INTO admin_login_tbl (username, password) VALUES ('admin', '<hashed_password>');
```

### Running the Application

#### ASP.NET Core Razor Pages (Recommended)
1. Clone this repository:
   ```bash
   git clone https://github.com/Terry-M26/LibraryManagementSystem.git
   ```
2. Open `LibraryManagementSystemRazor/LibraryManagementSystemRazor.csproj` in Visual Studio
3. Update the connection string in `appsettings.json` if your SQL Server instance name differs:
   ```json
   "ConnectionStrings": {
     "con": "Data Source=.\\SQLEXPRESS;Initial Catalog=LibraryManagementSystemDb;Integrated Security=True;TrustServerCertificate=True"
   }
   ```
4. Build and run (`F5`)

#### ASP.NET Web Forms (Legacy)
1. Open `LibraryManagementSystem.sln` in Visual Studio
2. Update the connection string in `Web.config` if your SQL Server instance name differs:
   ```xml
   <connectionStrings>
       <add name="con"
            connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=LibraryManagementSystemDb;Integrated Security=True"
            providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
3. Build the solution (`Ctrl + Shift + B`)
4. Run the project (`F5` or `Ctrl + F5`)

---

## Usage

### As a Member
1. Click **Sign Up** to create an account
2. Log in with your Member ID and password
3. Browse and search the book collection

### As an Admin
1. Navigate to **Admin Login** from the footer
2. Log in with admin credentials
3. Access the admin panel to manage books, authors, publishers, issue books, and manage members

---

## License

This project is open source and available for educational purposes.

---

## Acknowledgements

- [Bootstrap 5](https://getbootstrap.com/) — Responsive UI framework
- [Font Awesome](https://fontawesome.com/) — Icon library
- [jQuery DataTables](https://datatables.net/) — Table plugin for sorting and pagination
- [Google Fonts (Inter)](https://fonts.google.com/specimen/Inter) — Typography
