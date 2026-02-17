# 🛋️ Cozy Comfort Platform

A modern ASP.NET solution for managing products, carts, quotations, manufacturing flows, and distributor operations.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Status](https://img.shields.io/badge/Status-Active-success)](#)
[![Repository](https://img.shields.io/badge/GitHub-fcozy-181717?logo=github)](https://github.com/LahiruHarshana/fcozy.git)

## 📦 Repository
- GitHub: https://github.com/LahiruHarshana/fcozy.git

## 🧱 Solution Structure
- `CozyApp/` — ASP.NET MVC web application (UI + business flow)
- `CozyService/` — Service/API project for products and stock operations
- `finalcozy.sln` — Main solution file
- `run.sh` / `stop.sh` — Helper scripts for local run/stop

## ✨ Features
- Product listing and catalog interactions
- Cart, checkout, and order success flow
- Distributor and manufacturer related workflows
- Stock request and product service endpoints
- Entity Framework Core migrations and seed support

## 🚀 Quick Start
1. Restore dependencies:
   ```bash
   dotnet restore finalcozy.sln
   ```
2. Build solution:
   ```bash
   dotnet build finalcozy.sln
   ```
3. Run web app:
   ```bash
   dotnet run --project CozyApp/CozyComfortApp.csproj
   ```
4. Run service:
   ```bash
   dotnet run --project CozyService/CozyService.csproj
   ```

## 🛠️ Tech Stack
- ASP.NET Core (.NET 10)
- Entity Framework Core
- Razor Views
- SQL-backed persistence (via EF Core)

## 👨‍💻 Author
- Lahiru Harshana

## 📄 License
This project is currently for development/learning use unless otherwise specified.
