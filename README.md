# RailCar Trips Management System

A full-stack web application for managing railcar trips, built with .NET 10 and Blazor WebAssembly.

## 🚀 Features

- View and manage railcar trips
- Track equipment and events
- City-based trip management
- Modern, responsive UI with dark/light theme support
- RESTful API backend

## 🏗️ Architecture

This solution consists of multiple projects:

- **RailCar.API** - ASP.NET Core Web API (RESTful backend)
- **RailCar.Web** - Blazor WebAssembly (Frontend)
- **RailCar.Core** - Domain models, DTOs, and interfaces
- **RailCar.DataStore** - Entity Framework Core with SQLite
- **RailCar.Service** - Business logic layer

## 📋 Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- PowerShell (for startup scripts)

## 🛠️ Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/webney-ph/railcar-trips-management.git
   cd railcar-trips-management
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   
   **Option 1: Use the startup script (Recommended)**
   ```powershell
   .\start.ps1
   ```
   This will start both the API and Web app in separate windows.

   **Option 2: Manual start**
   
   Terminal 1 - Start API:
   ```bash
   cd Railcar.API
   dotnet run --launch-profile https
   ```
   
   Terminal 2 - Start Web App:
   ```bash
   cd RailCar.Web
   dotnet run --launch-profile https
   ```

4. **Access the application**
   - Web App: https://localhost:5001
   - API: https://localhost:7001
   - API Swagger: https://localhost:7001/swagger

## 🔄 Restart

If you need to restart the applications:
```powershell
.\restart.ps1
```

## 📊 Database

The application uses SQLite with the database file located at `Railcar.API/railcar.db`. The database is automatically seeded with sample data on first run.

## 🎨 Features

- **Dark/Light Theme**: Toggle between themes using the theme switcher in the top-right corner
- **Trip Management**: View all railcar trips with equipment and event details
- **Responsive Design**: Works on desktop and mobile devices

## 🔧 Development

### Project Structure
```
├── Railcar.API/          # Web API project
├── RailCar.Web/          # Blazor WebAssembly frontend
├── Railcar.Core/         # Domain models and interfaces
├── Railcar.DataStore/    # EF Core DbContext and repositories
├── Railcar.Service/      # Business logic services
└── reference/            # Reference data files
```

### Technologies Used
- .NET 10
- ASP.NET Core Web API
- Blazor WebAssembly
- Entity Framework Core
- SQLite
- Radzen Blazor Components

## 📝 API Endpoints

- `GET /api/trips` - Get all trips
- `GET /api/trips/{id}` - Get trip by ID

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License.

## 👥 Contact

For questions or support, please open an issue in the GitHub repository.
