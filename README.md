# SDA Construction Management System

## Overview

SDA Construction Management System is an ASP.NET Core MVC application for tracking construction projects, budgets, expenses, and materials. It uses Entity Framework Core with MariaDB for the active application database. The original SQLite database remains preserved as a local backup.

## Technologies

- C# and ASP.NET Core MVC on .NET 10
- Razor Views and Bootstrap 5
- Entity Framework Core 9 with Pomelo.EntityFrameworkCore.MySql
- MariaDB relational database
- HTML, CSS, JavaScript, Bootstrap Icons

## Features

- Responsive navy, orange, white, and light-grey dashboard layout
- Database-backed dashboard totals and recent projects
- Project CRUD with search, status filtering, date validation, duplicate-name protection, and delete confirmation
- Budget allocation and CRUD with project association and positive amount validation
- Expense recording and CRUD with project association, categories, dates, and positive amount validation
- Materials catalogue CRUD with stock quantities and unit prices
- Project-material assignment using the normalized `ProjectMaterials` relationship
- Reports showing real project budget, expense, and remaining-budget totals
- Printable report action using the browser print dialog
- Antiforgery protection on state-changing forms
- ASP.NET Core Identity authentication with secure password hashing
- Administrator, Project Manager, and Engineer roles
- Environment-variable administrator bootstrap without committed credentials

## Database design

The active database is MariaDB, using the `SDAConstructionManagementSystem` database on `127.0.0.1:3306`. It contains:

- `Projects`
- `Budgets`
- `Expenses`
- `Materials`
- `ProjectMaterials`

Projects have one-to-many relationships with budgets and expenses. Projects and materials have a many-to-many relationship through `ProjectMaterials`. Project and material names are unique, and related budgets/expenses/material assignments use foreign keys.

The original SQLite database is preserved at `Data/sda-construction.db`; it is not deleted or modified by the provider switch. The MariaDB database is initialized through EF Core migrations. The MariaDB password must be supplied through User Secrets or environment-specific configuration and must not be committed to source control.

## MariaDB setup

1. Start MariaDB in XAMPP or the MariaDB service and confirm that `127.0.0.1:3306` is reachable.
2. In the project directory, store the local password using User Secrets. Do not put it in `appsettings.json`:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=SDAConstructionManagementSystem;User=root;Password=your-local-password;"
   ```

3. Start the application. EF Core creates the provider-aware MariaDB schema on first run.
4. Open phpMyAdmin and select `SDAConstructionManagementSystem` to view the tables.

If the root account has no password, omit the `Password=...` portion. Use the same host, port, user, and password configured by the local MariaDB installation.

If startup previously failed with a missing `AspNetRoles` table or a `BLOB/TEXT column used in key specification` error, the MariaDB database may be partially initialized. Because the application data has not been migrated into this new database yet, reset only the MariaDB database in phpMyAdmin and start the application again:

```sql
DROP DATABASE IF EXISTS `SDAConstructionManagementSystem`;
CREATE DATABASE `SDAConstructionManagementSystem`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
```

Do not run this reset against the SQLite file or any database containing records you want to keep.

## Running the application

1. Install the .NET 10 SDK.
2. Open `SDAConstructionManagementSystem.slnx` in Visual Studio.
3. Restore NuGet packages.
4. Select the `https` profile, or run:

   ```powershell
   dotnet run --launch-profile https
   ```

5. Browse to `https://localhost:7047`.

The HTTP profile is also available at `http://localhost:5278`.

## Demonstration sequence

1. Open the dashboard and confirm the initial totals are zero.
2. Create a project with a valid date range and status.
3. Open the project details page.
4. Allocate a budget to the project.
5. Record an expense against the project.
6. Register a material and assign it to the project.
7. Return to the dashboard and confirm the financial totals update.
8. Open Reports and print the project financial summary.
9. Test edit and delete operations, including the confirmation prompts.
10. Submit invalid negative amounts or an invalid date range and confirm validation messages appear.

## Testing performed

The application has been built successfully with .NET 10. The dashboard, project, budget, expense, material, project-material assignment, and report GET routes were started locally and returned HTTP 200 responses. The MariaDB provider configuration builds successfully; database startup requires valid local MariaDB credentials.

## Administrator setup

Set these environment variables before the first application start to create the initial administrator. Use a unique password that is at least 12 characters and includes uppercase, lowercase, a number, and a non-alphanumeric character. The values are never stored in source code.

```powershell
$env:SDA_ADMIN_EMAIL = "your-admin@example.com"
$env:SDA_ADMIN_PASSWORD = "Use-a-private-password-123!"
dotnet run --launch-profile https
```

The application creates the three roles automatically: `Administrator`, `Project Manager`, and `Engineer`. Once the administrator account exists, remove the password environment variable from the shell or replace it with a secure secret-management value. The sign-in page is `/Account/Login`.

## Security status

Application pages require authentication and use ASP.NET Core Identity password hashing, cookie authentication, lockout-on-failure, antiforgery tokens, and server-side validation. The current controllers allow all authenticated roles; finer-grained administrator-only screens can be added when those screens are introduced.
