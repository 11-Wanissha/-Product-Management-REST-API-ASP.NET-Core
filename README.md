# Product Management REST API (ASP.NET Core)

A CRUD REST API for managing products, built with ASP.NET Core Web API, SQL Server and Scalar.

## Features

- Get all products
- Get a product by ID
- Create a product
- Partially update a product (PATCH)
- Delete a product
- DTOs for API requests and responses

## Tools and Technologies

| Category | Tool |
| --- | --- |
| Language | C# |
| Framework | ASP.NET Core Web API (.NET) |
| Database | SQL Server on Azure SQL Edge |
| Container | Docker |
| API documentation and testing | Scalar, OpenAPI v1 |
| Secret management | .NET User Secrets |

## Getting Started

### Prerequisites

- .NET SDK
- Docker

### 1. Clone the repository

```bash
git clone <repository-url>
cd <project-folder>
```

The next commands use bash/zsh. Run the `dotnet` commands in the folder that contains the `.csproj` file.

### 2. Start the database

```bash
docker run -e "ACCEPT_EULA=1" \
  -e "MSSQL_SA_PASSWORD=<YourStrongPassword>" \
  -p 127.0.0.1:1433:1433 \
  --name sql-edge -d mcr.microsoft.com/azure-sql-edge
```

> Azure SQL Edge was retired on September 30, 2025 and no longer receives updates. Use it for local learning only.

### 3. Set the connection string

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=<YourDb>;User Id=sa;Password=<YourStrongPassword>;TrustServerCertificate=True"
```

### 4. Prepare the database

Create the database and the product table before running the API.

### 5. Run the API

```bash
dotnet run
```

Open `http://localhost:<port>/scalar/v1`, using the port shown in the terminal.

## API Endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get a product by ID |
| POST | `/api/products` | Create a product |
| PATCH | `/api/products/{id}` | Partially update a product |
| DELETE | `/api/products/{id}` | Delete a product |
