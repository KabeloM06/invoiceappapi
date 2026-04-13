# InvoiceAppApi

A .NET 9 ASP.NET Core REST API for managing invoices and invoice items. This API provides endpoints to create, read, update, and delete invoices and their associated line items. It uses Entity Framework Core with SQLite for data persistence.

## Features

- **Invoice Management**: Create, retrieve, update, and delete invoices
- **Invoice Items**: Manage line items within invoices (hours, rates, amounts)
- **CORS Support**: Pre-configured for Angular frontend running on localhost:4200
- **OpenAPI/Swagger**: Built-in API documentation
- **SQLite Database**: Lightweight, file-based database with automatic migrations
- **Structured Logging**: Development-friendly logging output

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0) or later
- Windows, macOS, or Linux

## Installation

1. Clone the repository:

   ```bash
   git clone <repository-url>
   cd InvoiceAppApi
   ```

2. Restore NuGet packages (automatic on first run):
   ```bash
   dotnet restore
   ```

## Running the Application

### Development Mode

```bash
dotnet run
```

The API will start on **http://localhost:5244** and **https://localhost:7042**.

### With Specific Port

```bash
dotnet run --urls http://localhost:5244
```

### Build and Run

```bash
dotnet build
dotnet bin/Debug/net9.0/InvoiceAppApi.exe
```

## Database

- **Database**: SQLite (file-based at `invoice.db`)
- **Migrations**: Automatically applied on startup
- **Sample Data**: Pre-populated with 5 invoices for testing

The database will be created automatically in the application root directory.

## API Endpoints

### Invoices

| Method | Endpoint             | Description        |
| ------ | -------------------- | ------------------ |
| GET    | `/api/invoices`      | Get all invoices   |
| GET    | `/api/invoices/{id}` | Get invoice by ID  |
| POST   | `/api/invoices`      | Create new invoice |
| PUT    | `/api/invoices/{id}` | Update invoice     |
| DELETE | `/api/invoices/{id}` | Delete invoice     |

### Invoice Items

| Method | Endpoint                          | Description         |
| ------ | --------------------------------- | ------------------- |
| POST   | `/api/invoices/{invoiceId}/items` | Add item to invoice |
| PUT    | `/api/invoices/items/{itemId}`    | Update invoice item |
| DELETE | `/api/invoices/items/{itemId}`    | Delete invoice item |

## Project Structure

```
InvoiceAppApi/
├── Controllers/          # API endpoint controllers
├── Data/                # Entity Framework DbContext
├── Migrations/          # EF Core migrations
├── Models/              # Invoice and InvoiceItem models
├── Properties/          # Launch settings
├── Program.cs           # Application entry point and configuration
├── InvoiceAppApi.csproj # Project file with dependencies
└── invoice.db           # SQLite database (auto-created)
```

## Configuration

### CORS

The API is configured to accept requests from Angular frontend at `http://localhost:4200`. To change this, edit `Program.cs`:

```csharp
policy.WithOrigins("http://your-frontend-url")
```

### Logging

Logging is configured in `appsettings.Development.json`. Set log levels as needed:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

## Development Notes

- **Https Redirection**: Disabled in development. Enable in production in `Program.cs`.
- **JSON Serialization**: Configured to ignore circular references between Invoice and InvoiceItem.
- **Entity Framework**: Using InMemory or SQLite depending on configuration

## Troubleshooting

### Port Already in Use

If port 5244 is already in use:

```bash
dotnet run --urls http://localhost:5245
```

Update your frontend API URL accordingly.

### Database Issues

To reset the database, delete `invoice.db` and restart the application.

### CORS Errors

Ensure the frontend is running on `http://localhost:4200` or update the CORS policy in `Program.cs`.

## Technologies

- **.NET 9**: Latest LTS release
- **ASP.NET Core**: Web framework
- **Entity Framework Core 9**: ORM
- **SQLite**: Database
- **System.Text.Json**: JSON serialization

## License

Proprietary - All rights reserved

## Support

For issues or questions, contact the development team.
