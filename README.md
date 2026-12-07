# CampusCore — Student Management System (Blazor)

A responsive Blazor Web App for student records, courses, attendance, grades/results, and fee tracking.

## Tech stack
- .NET 10 / Blazor Web App with Interactive Server components
- C#
- Entity Framework Core 10
- SQL Server / LocalDB
- Bootstrap 5 and custom responsive CSS

## Included modules
- Dashboard metrics
- Student records: create, edit, search, delete
- Course catalog: add and delete courses
- Attendance tracking
- Grade records with automatic letter-grade calculation
- Fee records, payment totals, and balances

## Run locally
1. Install the .NET 10 SDK and SQL Server LocalDB (or use a SQL Server instance).
2. Update `ConnectionStrings:SchoolDb` in `appsettings.json` to your SQL Server connection.
3. Open a terminal in this folder:
   ```bash
   dotnet restore
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   dotnet run
   ```
4. Open the HTTPS URL printed by the app.

## Notes
This is a functional academic-project starter. Before production deployment, add ASP.NET Core Identity, role authorization, audit logging, robust validation, backups, and secure secrets management. No demo credentials are embedded.
