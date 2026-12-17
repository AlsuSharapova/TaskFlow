# TaskFlow

REST API for task management.

**Stack:** C#, .NET 9, ASP.NET Core Web API, EF Core, SQL Server, Swagger

![Swagger UI](swagger.png)

## Features
- CRUD operations for tasks
- DTOs and input validation
- Service layer with dependency injection
- Consistent error responses (ProblemDetails)

## Endpoints
| Method | URL | Description |
|---|---|---|
| GET | /api/todos | Get all tasks |
| GET | /api/todos/{id} | Get a task by id |
| POST | /api/todos | Create a task |
| PUT | /api/todos/{id} | Update a task |
| DELETE | /api/todos/{id} | Delete a task |

## Run locally
1. Clone the repository and open the solution in Visual Studio.
2. Right-click the project → **Manage User Secrets** and add your connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=TaskFlowDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  }
}
```

3. Run `Update-Database` in Package Manager Console.
4. Start the project and open `/swagger`.
