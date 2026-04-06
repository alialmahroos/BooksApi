## Course Modules Covered

| Module | Topic | Where in Code |
|--------|-------|---------------|
| 1 | .NET, C#, NuGet packages | Project structure, `BooksApi.csproj` |
| 2 | Web API, CRUD, Routing, DI, Error Handling, Logging | `BooksController`, `IBookService`/`BookService`, `Program.cs` |
| 3 | Serialization & Deserialization (JSON, XML) | `SerializationController`, `JsonPropertyName` attributes |
| 4 | Custom Middleware, Swagger/OpenAPI | `RequestLoggingMiddleware`, Swagger config |

## Tech Stack
- ASP.NET Core 8 Web API
- Entity Framework Core (In-Memory Database)
- Swagger / OpenAPI
- System.Text.Json & XmlSerializer

## Project Structure
```
BooksApi/
├── Controllers/
│   ├── BooksController.cs          # CRUD endpoints with DI & logging
│   └── SerializationController.cs  # JSON/XML serialization demos
├── Data/
│   └── AppDbContext.cs             # EF Core DbContext
├── Middleware/
│   └── RequestLoggingMiddleware.cs # Custom middleware
├── Models/
│   └── Book.cs                    # Model with JSON attributes
├── Services/
│   ├── IBookService.cs            # Service interface (DI)
│   └── BookService.cs             # Service implementation
└── Program.cs                     # App config, DI, middleware pipeline
```

## How to Run
```bash
dotnet run
```
Then open: `http://localhost:5062/swagger`

## API Endpoints

### Books (CRUD)
| Method | URL | Description |
|--------|-----|-------------|
| GET | /api/books | Get all books |
| GET | /api/books/{id} | Get book by ID |
| POST | /api/books | Create a book |
| PUT | /api/books/{id} | Update a book |
| DELETE | /api/books/{id} | Delete a book |

### Serialization Demos
| Method | URL | Description |
|--------|-----|-------------|
| POST | /api/serialization/to-json | Serialize book to JSON |
| POST | /api/serialization/from-json | Deserialize JSON to book |
| POST | /api/serialization/to-xml | Serialize book to XML |

## Sample Request
```json
POST /api/books
{
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "year": 2008
}
```
