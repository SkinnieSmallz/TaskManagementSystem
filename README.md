# Task Management System

A full-stack ASP.NET Core MVC web application for managing tasks with a RESTful API, built using ADO.NET for database operations.

## Technologies Used

- **Backend**: ASP.NET Core MVC (.NET 8)
- **Data Access**: ADO.NET with SQL Server
- **Frontend**: HTML5, CSS3, JavaScript
- **UI Framework**: Bootstrap 5
- **Icons**: Bootstrap Icons
- **API**: RESTful Web API

## Features

- ✅ Complete CRUD operations for tasks
- ✅ Task prioritization (Low, Medium, High)
- ✅ Task categorization
- ✅ Due date tracking
- ✅ Task completion status
- ✅ RESTful API for external integrations
- ✅ Responsive design
- ✅ Filter tasks by status
- ✅ Real-time task toggle via API

## Project Structure

```
TaskManagementSystem/
├── TaskManagementSystem.sln
├── DatabaseSetup.sql
├── README.md
├── PRACTICE_TASKS.md
└── TaskManagementSystem/
    ├── TaskManagementSystem.csproj
    ├── Program.cs
    ├── appsettings.json
    ├── Controllers/
    │   ├── HomeController.cs
    │   └── TaskController.cs
    ├── Api/
    │   └── TasksApiController.cs
    ├── Models/
    │   ├── TaskItem.cs
    │   └── ErrorViewModel.cs
    ├── Data/
    │   └── DatabaseHelper.cs
    ├── Views/
    │   ├── _ViewStart.cshtml
    │   ├── _ViewImports.cshtml
    │   ├── Home/
    │   │   ├── Index.cshtml
    │   │   └── About.cshtml
    │   ├── Task/
    │   │   ├── Index.cshtml
    │   │   ├── Create.cshtml
    │   │   ├── Edit.cshtml
    │   │   ├── Details.cshtml
    │   │   └── Delete.cshtml
    │   └── Shared/
    │       ├── _Layout.cshtml
    │       └── _ValidationScriptsPartial.cshtml
    └── wwwroot/
        ├── css/
        │   └── site.css
        └── js/
            ├── site.js
            └── tasks.js
```

## Setup Instructions

### Prerequisites

- Visual Studio 2022 or later
- .NET 8 SDK
- SQL Server (LocalDB, Express, or Full version)
- SQL Server Management Studio (optional)

### Database Setup

1. Open SQL Server Management Studio or Azure Data Studio
2. Connect to your SQL Server instance
3. Open and execute the `DatabaseSetup.sql` script
4. Verify the database and tables were created successfully

### Application Setup

1. Open `TaskManagementSystem.sln` in Visual Studio
2. Update the connection string in `appsettings.json` if needed:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=TaskManagementDB;Integrated Security=true;TrustServerCertificate=true;"
   }
   ```
3. Build the solution (Ctrl+Shift+B)
4. Run the application (F5)

## API Endpoints

### Base URL: `/api/TasksApi`

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/TasksApi` | Get all tasks |
| GET | `/api/TasksApi/{id}` | Get task by ID |
| POST | `/api/TasksApi` | Create new task |
| PUT | `/api/TasksApi/{id}` | Update existing task |
| DELETE | `/api/TasksApi/{id}` | Delete task |
| POST | `/api/TasksApi/{id}/toggle` | Toggle task completion |

### Example API Usage

**Get All Tasks:**
```http
GET /api/TasksApi
```

**Create Task:**
```http
POST /api/TasksApi
Content-Type: application/json

{
  "title": "New Task",
  "description": "Task description",
  "priority": "High",
  "category": "Work",
  "dueDate": "2024-12-31T10:00:00",
  "isCompleted": false
}
```

**Update Task:**
```http
PUT /api/TasksApi/1
Content-Type: application/json

{
  "id": 1,
  "title": "Updated Task",
  "description": "Updated description",
  "priority": "Medium",
  "category": "Personal",
  "dueDate": "2024-12-25T10:00:00",
  "isCompleted": false
}
```

**Toggle Task Completion:**
```http
POST /api/TasksApi/1/toggle
```

## Database Schema

### Tasks Table

| Column | Type | Description |
|--------|------|-------------|
| Id | INT | Primary key (auto-increment) |
| Title | NVARCHAR(200) | Task title (required) |
| Description | NVARCHAR(1000) | Task description (optional) |
| IsCompleted | BIT | Completion status |
| CreatedDate | DATETIME | Creation timestamp |
| DueDate | DATETIME | Due date (optional) |
| Priority | NVARCHAR(50) | Priority level (Low/Medium/High) |
| Category | NVARCHAR(100) | Task category |

### Database Views

- `vw_PendingTasks` - All incomplete tasks
- `vw_OverdueTasks` - Incomplete tasks past due date
- `vw_HighPriorityTasks` - All high priority incomplete tasks

### Stored Procedures

- `sp_GetTasksByCategory` - Get tasks filtered by category
- `sp_GetTaskStatistics` - Get task statistics (total, completed, pending, etc.)

## Features for Practice

This project includes various features to practice:

1. **ADO.NET Operations**: Connection management, SqlCommand, SqlDataReader, parameterized queries
2. **MVC Pattern**: Controllers, Views, Models separation
3. **RESTful API**: HTTP methods, status codes, JSON responses
4. **Frontend**: Bootstrap components, JavaScript DOM manipulation, AJAX calls
5. **Database Design**: Tables, views, stored procedures, functions, indexes

## Testing the Application

1. **Web Interface**: Navigate to `https://localhost:5001` (or the port shown in VS)
2. **API Testing**: Use tools like Postman, Swagger, or curl to test API endpoints
3. **Database**: Query directly using SSMS to verify data operations

## Troubleshooting

### Connection Issues
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure database exists (run DatabaseSetup.sql)
- Check Windows Firewall settings

### Build Errors
- Restore NuGet packages
- Clean and rebuild solution
- Check .NET 8 SDK is installed

## Learning Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [ADO.NET Guide](https://docs.microsoft.com/dotnet/framework/data/adonet)
- [Bootstrap Documentation](https://getbootstrap.com/docs/5.3)
- [SQL Server Tutorial](https://www.sqlservertutorial.net)

## License

This is a practice project for educational purposes.
