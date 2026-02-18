# 🛋️ Cozy Comfort Platform

A modern ASP.NET solution for managing products, carts, quotations, manufacturing flows, and distributor operations.

---

## 📋 Prerequisites

### 1. Install .NET 10 SDK

1. Open your browser and go to the official .NET download page:
   **https://dotnet.microsoft.com/download/dotnet/10.0**

2. Under the **SDK** section, click the **Windows x64** installer (e.g., `dotnet-sdk-10.x.x-win-x64.exe`).

3. Run the downloaded installer and follow the on-screen prompts. Accept the license and click **Install**.

4. After installation, **open a new Command Prompt** or **PowerShell** window and verify it installed correctly:
   ```
   dotnet --version
   ```
   You should see a version starting with `10.`.

### 2. Install Git (if not already installed)

1. Download Git for Windows from: **https://git-scm.com/download/win**
2. Run the installer with the default settings.
3. Verify:
   ```
   git --version
   ```

---

## 🚀 Getting Started

### Step 1 — Clone the Repository

Open **Command Prompt** or **PowerShell** and run:

```
git clone https://github.com/repo/fcozy.git
cd fcozy
```

### Step 2 — Run the Project

Simply double-click `run.bat` in File Explorer, **or** run it from the terminal:

```
run.bat
```

This script will automatically:
- ✅ Check that the .NET SDK is installed
- ✅ Restore all NuGet packages
- ✅ Build both projects
- ✅ Clear any processes already using the required ports
- ✅ Start the **CozyService API** (port 5145) and **CozyApp Web** (port 5095)

Once complete, you will see:

```
===================================================
  All services are running!
===================================================

  Web App:        http://localhost:5095
  API Swagger:    http://localhost:5145/swagger
```

### Step 3 — Open in Browser

- **Web App**: [http://localhost:5095](http://localhost:5095)
- **API (Swagger)**: [http://localhost:5145/swagger](http://localhost:5145/swagger)

---

## 🔑 Login Credentials

### Seller
| Field    | Value             |
|----------|-------------------|
| URL      | http://localhost:5095/Account/Login |
| Email    | seller@cozy.com   |
| Password | Seller@2026       |

### Distributors
| Distributor | Email                            | Password       |
|-------------|----------------------------------|----------------|
| Aura        | auralogistichub@cozy.com         | Aura@2026      |
| Nexus       | nexussupplychain@cozy.com        | Nexus@2026     |
| Velocity    | velocitydistribution@cozy.com    | Velocity@2026  |

Distributor login page: http://localhost:5095/Account/DistributorLogin

---

## 🛑 Stopping the Project

Double-click `stop.bat` in File Explorer, **or** run it from the terminal:

```
stop.bat
```

This will terminate both services.

---

## �️ Manual Run (Without Script)

If you prefer to run everything manually instead of using `run.bat`:

**Terminal 1 — Start the API:**
```
cd CozyService
dotnet run --launch-profile http
```

**Terminal 2 — Start the Web App (open a new Command Prompt):**
```
cd CozyApp
dotnet run --launch-profile http
```

> **Important:** Start the API first (Terminal 1) and wait until you see `CozyService Database Ready!` before starting the Web App.

---

## 🧱 Solution Structure

| Folder / File      | Description                                      |
|---------------------|--------------------------------------------------|
| `CozyApp/`          | ASP.NET MVC web application (UI + business flow) |
| `CozyService/`      | Service/API project for products and stock        |
| `finalcozy.sln`     | Main solution file                                |
| `run.bat`           | Script to start both services (Windows)           |
| `stop.bat`          | Script to stop both services (Windows)            |

## ✨ Features

- Product listing and catalog interactions
- Cart, checkout, and order success flow
- Distributor and manufacturer workflows
- Stock request and product service endpoints
- Entity Framework Core migrations with auto-seed

## 🛠️ Tech Stack

- ASP.NET Core (.NET 10)
- Entity Framework Core
- Razor Views
- SQLite database
