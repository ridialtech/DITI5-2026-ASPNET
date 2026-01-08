# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a dual-project ASP.NET solution containing two separate web applications targeting .NET Framework 4.8:

1. **Mvc** - ASP.NET MVC 5 application with Razor views
2. **WebForm** - ASP.NET Web Forms application

Both applications implement ASP.NET Identity 2.2.4 authentication with Entity Framework 6.4.4 for user management and share similar authentication infrastructure via OWIN middleware.

## Architecture

### Authentication & Identity

Both projects use a parallel authentication architecture:
- **OWIN-based authentication** configured in `App_Start/Startup.Auth.cs`
- **ASP.NET Identity 2.2.4** with Entity Framework-based user store
- **ApplicationUser** model extending `IdentityUser` in `Models/IdentityModels.cs`
- **ApplicationDbContext** extending `IdentityDbContext<ApplicationUser>`
- Cookie-based authentication with external provider support (Google, Facebook, Twitter, Microsoft Account - currently commented out)
- Two-factor authentication support

### MVC Project Structure

- **Controllers/**: Standard MVC controllers (HomeController, AccountController, ManageController)
- **Views/**: Razor views organized by controller
- **Models/**: ViewModels for Account and Manage functionality, plus Identity models
- **App_Start/**: Configuration classes (RouteConfig, BundleConfig, FilterConfig, IdentityConfig)

### WebForm Project Structure

- **Account/**: All authentication-related .aspx pages and user controls
- **Models/**: Identity models plus IdentityHelper utility class for WebForms-specific auth operations
- **App_Start/**: Configuration classes (RouteConfig, BundleConfig, IdentityConfig)
- **Master Pages**: Site.Master and Site.Mobile.Master for layout

### Database Configuration

- Both projects use LocalDB with connection string named "DefaultConnection"
- MVC database: `aspnet-Mvc-20251113070328.mdf`
- Database files stored in `App_Data\` folder
- Entity Framework Code First approach

### Key Differences Between Projects

**MVC**:
- Async/await pattern used extensively (e.g., `GenerateUserIdentityAsync`)
- Controller-based routing
- Razor view engine

**WebForm**:
- Synchronous methods with async wrappers (e.g., `GenerateUserIdentity` wrapping to Task)
- Page-based routing with friendly URLs
- ASPX pages with code-behind
- Includes `IdentityHelper` static class with utility methods for request parsing and redirects

## Common Development Commands

### Building
```bash
# Build both projects (requires Visual Studio or MSBuild)
msbuild DITI52026.sln /p:Configuration=Debug
msbuild DITI52026.sln /p:Configuration=Release
```

### Running
- Both projects are configured to run on IIS Express
- **MVC**: http://localhost:54378/
- **WebForm**: http://localhost:59286/

### Package Management
```bash
# Restore NuGet packages (if needed)
nuget restore
```

## Important Notes

- The codebase contains French language comments (e.g., "Vous pouvez ajouter des données de profil")
- Both projects target .NET Framework 4.8 (not .NET Core/.NET 5+)
- Uses legacy ASP.NET Identity 2.x (not ASP.NET Core Identity)
- Bootstrap 5 is included for UI styling
- jQuery 3.7.0 is included for client-side scripting
- Entity Framework 6.4.4 is used (not EF Core)

## Technology Stack

- **Framework**: .NET Framework 4.8
- **Web Framework**: ASP.NET MVC 5.2.9 / ASP.NET Web Forms
- **Authentication**: ASP.NET Identity 2.2.4 with OWIN 4.2.2
- **ORM**: Entity Framework 6.4.4
- **UI**: Bootstrap 5, jQuery 3.7.0
- **Database**: SQL Server LocalDB
- il faut pas ecrire tu code css au niveau des pages vues