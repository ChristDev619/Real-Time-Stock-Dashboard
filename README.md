# 📈 Real-Time Stock Price Dashboard Done By Christian Chindy

A modern, real-time stock price monitoring application built with **.NET 8** and **Clean Architecture** principles. Features live price updates via SignalR, beautiful UI with animations, and persistent data storage using PostgreSQL.

## 🏗️ Architecture

This project follows **Clean Architecture** (also known as **Onion Architecture**), which promotes separation of concerns and dependency inversion:

- **Domain Layer**: Core business entities and models (no dependencies)
- **Application Layer**: Business logic and use cases (depends only on Domain)
- **Infrastructure Layer**: External implementations (database, APIs, SignalR)
- **API Layer**: Entry point and presentation (depends on Application and Infrastructure)

This architecture ensures maintainability, testability, and flexibility.

## ✨ Features

- 🔴 **Real-time Updates**: Live stock price updates using SignalR WebSockets
- 📊 **Interactive Charts**: Beautiful price history visualization with Chart.js
- 💾 **Data Persistence**: PostgreSQL database with Entity Framework Core
- 🎨 **Modern UI/UX**: Responsive design with Tailwind CSS, daisyUI, and smooth animations
- 🔄 **Auto-refresh**: Automatic price updates every 3 seconds
- 📱 **Responsive Design**: Works seamlessly on desktop and mobile devices
- 🎯 **SOLID Principles**: Clean, maintainable code following best practices

## 🛠️ Technology Stack

### Backend
- **.NET 8** - Modern C# framework
- **ASP.NET Core** - Web framework
- **SignalR** - Real-time communication
- **Entity Framework Core 8** - ORM
- **PostgreSQL** - Relational database
- **Alpha Vantage API** - Stock market data provider

### Frontend
- **Tailwind CSS** - Utility-first CSS framework
- **daisyUI** - Tailwind component library
- **Chart.js** - Data visualization
- **Iconify** - Icon library
- **Vanilla JavaScript** - No framework dependencies

## 📋 Prerequisites

Before running this application, ensure you have the following installed:

1. **.NET 8 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **PostgreSQL** - [Download here](https://www.postgresql.org/download/)
3. **Git** - For cloning the repository

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/StockApp.git
cd StockApp
```

### 2. Set Up PostgreSQL Database

1. Open **pgAdmin 4** or your PostgreSQL client
2. Create a new database named `StockApp`
3. Note your PostgreSQL credentials (host, port, username, password)

### 3. Configure Application Settings

Edit `src/StockApp.Api/appsettings.json` and update the connection string:

```json
{
  "ConnectionStrings": {
    "StockDatabase": "Host=localhost;Port=5432;Database=StockApp;Username=postgres;Password=YOUR_PASSWORD"
  },
  "AlphaVantage": {
    "ApiKey": "YOUR_API_KEY",
    "BaseUrl": "https://www.alphavantage.co",
    "Timeout": "00:00:10"
  }
}
```

**Note**: Get a free API key from [Alpha Vantage](https://www.alphavantage.co/support/#api-key).

### 4. Restore Dependencies

```bash
dotnet restore
```

### 5. Run Database Migrations

The application will automatically run migrations on startup, but you can also run them manually:

```bash
dotnet ef database update --project src/StockApp.Infrastructure --startup-project src/StockApp.Api
```

### 6. Run the Application

```bash
dotnet run --project src/StockApp.Api
```

The application will start and be available at:
- **HTTP**: `http://localhost:5064`
- **HTTPS**: `https://localhost:7268`

### 7. Access the Dashboard

Open your browser and navigate to:
```
http://localhost:5064
```

## 📁 Project Structure

```
StockApp/
├── src/
│   ├── StockApp.Domain/          # Domain layer (entities, models)
│   ├── StockApp.Application/      # Application layer (services, interfaces)
│   ├── StockApp.Infrastructure/   # Infrastructure layer (EF Core, SignalR, external APIs)
│   └── StockApp.Api/             # API layer (entry point, controllers, frontend)
│       └── wwwroot/              # Static files (HTML, CSS, JS)
├── README.md
└── StockApp.sln                  # Solution file
```

## 🔧 Configuration

### Stock Symbols

Edit `src/StockApp.Api/appsettings.json` to change the tracked stocks:

```json
{
  "Streaming": {
    "BroadcastInterval": "00:00:03",
    "Symbols": [ "MSFT", "AAPL", "NVDA", "AMZN", "TSLA" ]
  }
}
```

### Update Interval

Adjust the `BroadcastInterval` to change how frequently prices update (format: `HH:mm:ss`).

## 🧪 Development

### Building the Solution

```bash
dotnet build
```

### Running Tests

```bash
dotnet test
```

### Creating Migrations

```bash
dotnet ef migrations add MigrationName --project src/StockApp.Infrastructure --startup-project src/StockApp.Api
```

## 📝 API Endpoints

- `GET /api/stocks/{symbol}` - Get stock quote for a symbol
- `POST /api/stocks/{symbol}/refresh` - Force refresh stock quote
- `GET /api/config` - Get streaming configuration
- `WS /hubs/stocks` - SignalR hub for real-time updates

## 🌐 Deployment

### Azure App Service (Free Tier)

1. Create an Azure account (free tier available)
2. Create an App Service instance
3. Configure PostgreSQL connection string in App Settings
4. Deploy using Azure CLI or Visual Studio

### Other Options

- **Docker**: Containerize the application
- **AWS**: Deploy to AWS Elastic Beanstalk or EC2
- **Heroku**: Use Heroku's .NET buildpack

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

## 👨‍💻 Author

Built with ❤️ using Clean Architecture and SOLID principles.

---

**Note**: This application uses simulated price updates for demonstration purposes. For production use, integrate with a real-time stock market data provider.

