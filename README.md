# Introduction
Yet Another Library Application Api
This is a REST API that is built on top of Open Library Api.

# Getting Started
1.	This requires Visual Studio 2022 Community Edition or Visual Studio Code.
2.	It has dependencies on Mediatr 13, Sqllite database and Swagger.
3.	API references - https://openlibrary.org/api/

# Project Structure
1. yala.api - This is the main project that contains the API endpoints.
1. yala.core - This is the core project that contains the models, services and other core logic.
1. yala.api.tests - This is the test project that contains the unit tests for the API.
1. yala.core.tests - This is the test project that contains the unit tests for the core project.

# Configuration
The SQLite connection string is configurable in `appsettings.json`:
```json
"ConnectionStrings": {
  "LibraryDb": "Data Source=library.db"
}
```

# Database Migrations
This project uses Entity Framework Core with SQLite. To apply migrations:
```bash
dotnet ef database update --project yala.core --startup-project yala.api
```
To add a new migration after model changes:
```bash
dotnet ef migrations add <MigrationName> --project yala.core --startup-project yala.api --output-dir Data/Migrations
```

# API Endpoints
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/library/search/{query}` | Search the Open Library |
| POST | `/api/library/books` | Get all books |
| GET | `/api/library/books` | Get all books |
| GET | `/api/library/book/{isbn}` | Get a book by its ISBN |
| PUT | `/api/library/book/{isbn}` | Update an existing book by its ISBN |
| DELETE | `/api/library/book/{isbn}` | Delete a book by its ISBN |

Swagger UI is available at `https://localhost:7025/swagger/index.html` when running in Development mode.
