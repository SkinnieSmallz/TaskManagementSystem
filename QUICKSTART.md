# Quick Start Guide - Task Management System

## 🚀 Getting Started in 5 Minutes

### Step 1: Extract the Project
1. Extract `TaskManagementSystem.zip` to your desired location
2. Example: `C:\Projects\TaskManagementSystem`

### Step 2: Setup the Database
1. Open SQL Server Management Studio (SSMS) or Azure Data Studio
2. Connect to your SQL Server instance
3. Open `DatabaseSetup.sql` from the extracted folder
4. Press F5 or click Execute
5. Verify you see "Database setup completed successfully!"

### Step 3: Open in Visual Studio
1. Open Visual Studio 2022
2. Click "Open a project or solution"
3. Navigate to extracted folder
4. Open `TaskManagementSystem.sln`

### Step 4: Update Connection String (if needed)
1. Open `appsettings.json`
2. Update the connection string if you're not using localhost:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=TaskManagementDB;Integrated Security=true;TrustServerCertificate=true;"
}
```

Common connection strings:
- **LocalDB**: `Server=(localdb)\\mssqllocaldb;Database=TaskManagementDB;Trusted_Connection=True;TrustServerCertificate=true;`
- **SQL Express**: `Server=.\\SQLEXPRESS;Database=TaskManagementDB;Integrated Security=true;TrustServerCertificate=true;`
- **Full SQL Server**: `Server=localhost;Database=TaskManagementDB;Integrated Security=true;TrustServerCertificate=true;`

### Step 5: Build and Run
1. Press `Ctrl + Shift + B` to build
2. Press `F5` to run
3. Your default browser will open automatically
4. You should see the Task Management System home page!

---

## 🎯 What to Try First

### Basic Operations
1. Click "View Tasks" to see the sample data (10 tasks pre-loaded)
2. Click "Create Task" to add a new task
3. Try filtering tasks (All, Pending, Completed)
4. Edit a task by clicking the pencil icon
5. Mark a task complete by clicking the checkmark icon
6. View task details by clicking the eye icon

### Testing the API
1. Open a tool like Postman or use your browser
2. Navigate to: `https://localhost:XXXX/api/TasksApi` (replace XXXX with your port)
3. You should see all tasks in JSON format

Example API calls:
```
GET https://localhost:5001/api/TasksApi
GET https://localhost:5001/api/TasksApi/1
POST https://localhost:5001/api/TasksApi/{id}/toggle
```

---

## 📖 What You Have

### MVC Structure
- **Models**: `TaskItem.cs` - represents a task
- **Controllers**: 
  - `HomeController.cs` - home and about pages
  - `TaskController.cs` - task CRUD operations
- **Views**: All Razor views for rendering HTML
- **API**: `TasksApiController.cs` - RESTful API

### Database Access
- **DatabaseHelper.cs**: All ADO.NET code
  - Uses SqlConnection, SqlCommand, SqlDataReader
  - Parameterized queries for security
  - CRUD operations for tasks

### Frontend
- **Bootstrap 5**: Responsive design
- **Bootstrap Icons**: UI icons
- **Custom CSS**: site.css
- **JavaScript**: 
  - site.js - general functionality
  - tasks.js - task-specific features

### Database
- **Tasks table**: Stores all task data
- **3 Views**: PendingTasks, OverdueTasks, HighPriorityTasks
- **2 Stored Procedures**: GetTasksByCategory, GetTaskStatistics
- **1 Function**: GetCompletionPercentage
- **10 Sample Tasks**: Pre-loaded for testing

---

## 🛠️ Common Issues & Solutions

### Issue: Cannot connect to database
**Solution**: 
- Verify SQL Server is running (check Services)
- Test connection in SSMS first
- Update connection string in appsettings.json
- Check Windows Firewall

### Issue: Build errors about missing packages
**Solution**:
- Right-click solution → Restore NuGet Packages
- Clean solution (Build → Clean Solution)
- Rebuild solution (Build → Rebuild Solution)

### Issue: Port already in use
**Solution**:
- Visual Studio will automatically assign a new port
- Check launchSettings.json to see assigned ports

### Issue: Page not found (404)
**Solution**:
- Check URL matches the port shown in Visual Studio
- Default route is: `https://localhost:PORT/`

---

## 📚 Next Steps

1. **Read README.md**: Detailed documentation about the project
2. **Check PRACTICE_TASKS.md**: 30 practice tasks organized by difficulty
3. **Start with Junior Tasks**: Build confidence with simpler tasks
4. **Experiment**: Try breaking things and fixing them - best way to learn!

---

## 🎓 Learning Objectives

After completing this project and tasks, you'll understand:

✅ ASP.NET Core MVC architecture
✅ ADO.NET database operations
✅ SQL Server database design
✅ RESTful API development
✅ Bootstrap frontend development
✅ JavaScript DOM manipulation and AJAX
✅ CRUD operations
✅ Form handling and validation
✅ Routing in ASP.NET Core
✅ MVC design pattern

---

## 📞 Need Help?

1. Check the README.md for detailed documentation
2. Review the code comments - they explain key concepts
3. Use Visual Studio's IntelliSense (Ctrl + Space)
4. Debug with breakpoints (F9) to understand code flow
5. Check SQL Server error logs for database issues

---

## 🎉 You're All Set!

The project is ready to run with:
- ✅ Complete MVC application
- ✅ Working API
- ✅ Sample data in database
- ✅ Responsive UI
- ✅ 30 practice tasks to improve your skills

**Start coding and have fun learning!** 🚀

---

**Pro Tip**: Commit your code to Git after each completed task. This way you can always go back if something breaks!

```bash
git init
git add .
git commit -m "Initial commit - base project"
```

Then after each task:
```bash
git add .
git commit -m "Completed Task X: Description"
```
