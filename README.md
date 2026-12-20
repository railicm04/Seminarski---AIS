# Digital Marketing Agency Management System

Web application for managing a digital marketing agency: clients, campaigns, specialists, services, tasks and invoices.
Built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core**, **SQL Server** and **ASP.NET Core Identity**.

> **Status note.** The code was written without access to the .NET SDK, so it has **not been compiled or run yet**.
> Run `dotnet build` first and fix anything it reports.

## Features
- Administrator dashboard: total clients, total campaigns, active campaigns, completed campaigns, total specialists, outstanding invoices.
- Full CRUD (search/filter, validation, notifications, delete confirmation) for **Clients, Specialists, Services, Campaigns, Tasks, Invoices**.
- Specialist area: assigned campaigns, client information, own tasks, task status updates.
- Login, logout, registration (specialists only), profile, password change.
- Roles: **Administrator** and **Specialist**.

## Architecture (N-tier)
```
DigitalMarketingAgency.Web  (controllers, view models, Razor views)  -> references only BLL
DigitalMarketingAgency.BLL  (services, DTOs, business rules, Identity wrapper, DI + seeding) -> references DAL
DigitalMarketingAgency.DAL  (entities, DbContext, Fluent API configurations, migrations)
```
The "Task" entity is called `MarketingTask` in code (table `Tasks`) to avoid clashing with `System.Threading.Tasks.Task`.

## Business rules (BLL)
Campaign: existing client, valid (active) service, assignment only to an active specialist, deadline >= start date, statuses Pending/InProgress/Completed/Cancelled.
Task: existing campaign, assignment only to an active specialist, cannot be Completed without a specialist, statuses Pending/InProgress/Completed.
Invoice: positive amount, unique number, due date >= issue date, statuses Unpaid/Paid/Overdue (unpaid invoices past due become Overdue).
Records still referenced by others cannot be deleted (client with campaigns, specialist with work, service in use, campaign with invoices).

## Requirements
Visual Studio 2022 (ASP.NET workload) or .NET 8 SDK; SQL Server LocalDB or another SQL Server; `dotnet tool install --global dotnet-ef --version 8.*`.
(To use .NET 10, change `TargetFramework` to `net10.0` in the three csproj files and bump EF Core/Identity packages to 10.0.x.)

## Database setup
1. Connection string: `src/DigitalMarketingAgency.Web/appsettings.json` (LocalDB database `DigitalMarketingAgencyDb` by default).
2. Create the initial migration once:
   ```
   dotnet ef migrations add InitialCreate --project src/DigitalMarketingAgency.DAL --startup-project src/DigitalMarketingAgency.Web --output-dir Migrations
   ```
3. The database is created/updated automatically on start (`Migrate()`, or `EnsureCreated()` if no migration exists yet).

## Initial administrator (no hard-coded credentials)
```
cd src/DigitalMarketingAgency.Web
dotnet user-secrets set "Seed:AdminEmail" "admin@agency.local"
dotnet user-secrets set "Seed:AdminPassword" "<choose a strong password>"
```
In Development, if no password is set, a random one is generated and printed once in the console. Outside Development, no admin is created without a configured password (use env vars `Seed__AdminEmail` / `Seed__AdminPassword`).

Specialists: an administrator adds the specialist first (Specialists page); the specialist then uses **Register** with the same e-mail and gets the *Specialist* role.

## Run
```
dotnet run --project src/DigitalMarketingAgency.Web
```
or open `DigitalMarketingAgency.sln` in Visual Studio, set `DigitalMarketingAgency.Web` as startup project, press F5.
