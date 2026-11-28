# CampusDesk — ASP.NET Core Student Management Portal

A portfolio project demonstrating an ASP.NET Core MVC application with C#, Entity Framework Core, and SQLite.

## Features
- Student dashboard with summary statistics
- Create, view, edit, and delete student records
- Search students by name, admission number, or email
- Server-side validation and duplicate admission-number protection
- SQLite persistence through Entity Framework Core
- CSV export for student records
- Responsive Razor MVC interface

## Tech stack
- ASP.NET Core MVC (.NET 10)
- C# 14
- Entity Framework Core 10
- SQLite
- Razor Views, HTML5, CSS3, JavaScript
- GitHub Actions build workflow

## Prerequisites
- .NET 10 SDK
- Visual Studio 2026 (ASP.NET and web development workload) or VS Code

## Run locally
```bash
dotnet restore
dotnet run
```

Open the HTTPS URL printed by the app. The SQLite database is created automatically on first run.

## Project structure
```
.
├── .github/workflows/dotnet.yml
├── Controllers/
│   ├── HomeController.cs
│   └── StudentsController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   └── Student.cs
├── Properties/
│   └── launchSettings.json
├── Views/
│   ├── Home/
│   ├── Shared/
│   └── Students/
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── CampusDesk.csproj
├── Program.cs
└── appsettings.json
```

## Notes
This is a learning/portfolio application, not a production-ready student information system. Before production use, add authentication and authorization, audit logging, backups, stronger operational controls, and a proper migration/backup strategy. Run and test the application locally before presenting it as completed project experience.
