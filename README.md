# Student Management API

## About the Project

Student Management API is a RESTful Web API built with ASP.NET Core. It provides an organized way to manage student data using a three-tier architecture.

The project was developed as a practical learning project to understand backend development, API design, and separation of responsibilities between application layers.

## Technologies Used

- C#
- ASP.NET Core Web API
- ADO.NET
- Microsoft SQL Server
- T-SQL and Stored Procedures
- Swagger / OpenAPI
- Visual Studio

## Architecture

The project follows the **Three-Tier Architecture** pattern, separating the application into three main layers:

```text
Student Management API
│
├── Presentation Layer
│   └── StudentWebAPI
│
├── Business Logic Layer
│   └── StudentAPIBussnissLayer
│
└── Data Access Layer
    └── StudentAPIDataAccessLayer
```

### 1. Presentation Layer
Handles HTTP requests and responses through API controllers and communicates with the Business Logic Layer.

### 2. Business Logic Layer
Contains the application's business logic and handles communication between the API and the Data Access Layer.

### 3. Data Access Layer
Responsible for database operations using ADO.NET and SQL Server Stored Procedures.

## Database

The project uses Microsoft SQL Server to store student information.

The database operations are handled through stored procedures.

**To set up the database:**
1. Open SQL Server Management Studio (SSMS).
2. Restore the provided database backup or execute the database scripts.
3. Update the connection string in the application configuration to match your SQL Server instance.

## Getting Started

### Prerequisites

- Visual Studio 2022 or later.
- .NET 9 SDK.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).

### Running the Project

1. Clone this repository:

```bash
git clone (https://github.com/Maldyny/StudentsAPI.git)
```

2. Open the solution in Visual Studio.

3. Configure the SQL Server connection string.

4. Build the solution.

5. Run the StudentWebAPI project.

6. Open Swagger to explore and test the API endpoints.

## API Documentation

Swagger is integrated into the project to provide interactive API documentation and allow testing of the available endpoints.

## Author

Mohammed Al Odaini

**IT Graduate | Junior .NET Developer**
