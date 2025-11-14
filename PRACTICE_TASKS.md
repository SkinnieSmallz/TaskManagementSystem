# Practice Tasks for Task Management System

This document contains practice tasks organized by difficulty level to help you improve your .NET development skills.

---

## 🟢 JUNIOR LEVEL TASKS

### Task 1: Add Task Count Display
**Objective**: Show the total number of tasks on the home page

**Requirements**:
- Add a method to DatabaseHelper to count total tasks
- Display the count on the Home/Index page
- Show separate counts for completed and pending tasks

**Skills Practiced**: ADO.NET queries, MVC views, data display

**Hint**: Use `SELECT COUNT(*)` in SQL

---

### Task 2: Add Search Functionality
**Objective**: Implement a search box to filter tasks by title

**Requirements**:
- Add a search input field to the Task/Index page
- Create a search method in DatabaseHelper
- Use SQL LIKE operator for partial matching
- Display search results

**Skills Practiced**: SQL queries with LIKE, form handling, parameterized queries

**Hint**: Use `WHERE Title LIKE @SearchTerm` with wildcards (%)

---

### Task 3: Add Color Coding for Priority
**Objective**: Display tasks with different colors based on priority

**Requirements**:
- Modify Task/Index view to show different border colors
- Red for High priority
- Yellow for Medium priority
- Blue for Low priority

**Skills Practiced**: CSS, conditional rendering in Razor, Bootstrap classes

**Hint**: Use Bootstrap's `border-danger`, `border-warning`, `border-info` classes

---

### Task 4: Add Validation for Title Length
**Objective**: Ensure task titles are between 5 and 200 characters

**Requirements**:
- Add validation attributes to TaskItem model
- Display validation errors on Create and Edit pages
- Ensure validation works on both client and server side

**Skills Practiced**: Data annotations, model validation, client/server validation

**Hint**: Use `[StringLength]` and `[MinLength]` attributes

---

### Task 5: Display Task Age
**Objective**: Show how many days ago each task was created

**Requirements**:
- Add a method to calculate days since creation
- Display "Created X days ago" on each task card
- Handle singular/plural properly (1 day vs 2 days)

**Skills Practiced**: DateTime manipulation, Razor syntax, helper methods

**Hint**: Use `(DateTime.Now - task.CreatedDate).TotalDays`

---

### Task 6: Add a "Mark All Complete" Feature
**Objective**: Create a button to mark all pending tasks as complete

**Requirements**:
- Add a button to Task/Index page
- Create a method in DatabaseHelper to update all pending tasks
- Show a success message after operation
- Refresh the page to show updated tasks

**Skills Practiced**: Bulk operations, SQL UPDATE, TempData messages

**Hint**: Use `UPDATE Tasks SET IsCompleted = 1 WHERE IsCompleted = 0`

---

### Task 7: Create a Task Statistics Page
**Objective**: Display statistics about tasks

**Requirements**:
- Create a new view (Task/Statistics)
- Show total tasks, completed tasks, pending tasks
- Show count by priority (High, Medium, Low)
- Display completion percentage

**Skills Practiced**: SQL aggregation, multiple queries, data visualization

**Hint**: Use COUNT and GROUP BY in SQL

---

### Task 8: Add Sort Options
**Objective**: Allow users to sort tasks by different criteria

**Requirements**:
- Add dropdown to select sort option (Date, Priority, Title)
- Implement sorting in DatabaseHelper
- Update Task/Index to show sorted results

**Skills Practiced**: SQL ORDER BY, dropdown lists, query parameters

**Hint**: Use dynamic ORDER BY based on parameter

---

### Task 9: Export Tasks to CSV
**Objective**: Create a button to download tasks as CSV file

**Requirements**:
- Add an Export button on Task/Index
- Create an action method to generate CSV
- Return file for download
- Include all task fields in CSV

**Skills Practiced**: File generation, CSV format, FileResult

**Hint**: Use `StringBuilder` to build CSV content, return `File()` result

---

### Task 10: Add Task Notes Field
**Objective**: Add an additional notes field to tasks

**Requirements**:
- Add Notes column to database (NVARCHAR)
- Update DatabaseHelper methods
- Add Notes field to Create and Edit forms
- Display notes on Details page

**Skills Practiced**: Database schema changes, ALTER TABLE, CRUD updates

**Hint**: Run `ALTER TABLE Tasks ADD Notes NVARCHAR(500)` in SQL

---

## 🟡 INTERMEDIATE LEVEL TASKS

### Task 11: Implement Pagination
**Objective**: Add pagination to the task list when there are many tasks

**Requirements**:
- Display 10 tasks per page
- Add Previous/Next buttons
- Show current page and total pages
- Update DatabaseHelper to support OFFSET and FETCH

**Skills Practiced**: SQL pagination, query parameters, navigation logic

**Hint**: Use `OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY`

---

### Task 12: Add User Authentication
**Objective**: Implement basic login system using ASP.NET Core Identity

**Requirements**:
- Install Microsoft.AspNetCore.Identity packages
- Create Users table
- Add registration and login pages
- Require authentication to access tasks
- Associate tasks with users

**Skills Practiced**: ASP.NET Core Identity, authentication, authorization, foreign keys

**Hint**: Use scaffolding for Identity pages

---

### Task 13: Create Task Activity Log
**Objective**: Track all changes made to tasks

**Requirements**:
- Create TaskHistory table (TaskId, Action, ChangeDate, Details)
- Log when tasks are created, updated, deleted, or completed
- Display task history on Details page
- Use transactions to ensure log is saved with changes

**Skills Practiced**: Audit trails, transactions, SqlTransaction, logging

**Hint**: Use `SqlTransaction` to wrap operations

---

### Task 14: Add Task Attachments
**Objective**: Allow users to upload files and attach them to tasks

**Requirements**:
- Create Attachments table (Id, TaskId, FileName, FilePath, UploadDate)
- Add file upload to Create/Edit forms
- Store files in wwwroot/uploads folder
- Display attachments on Details page with download links
- Validate file types and size

**Skills Practiced**: File uploads, IFormFile, file system operations, validation

**Hint**: Use `IFormFile` parameter, save with unique filename

---

### Task 15: Implement Soft Delete
**Objective**: Instead of permanently deleting, mark tasks as deleted

**Requirements**:
- Add IsDeleted column to Tasks table
- Modify Delete method to set IsDeleted = true
- Update all queries to filter out deleted tasks
- Create a "Recycle Bin" page to restore deleted tasks
- Add permanent delete option

**Skills Practiced**: Soft delete pattern, WHERE clauses, data recovery

**Hint**: Add `WHERE IsDeleted = 0` to all SELECT queries

---

### Task 16: Add Task Dependencies
**Objective**: Allow tasks to depend on other tasks

**Requirements**:
- Create TaskDependencies table (TaskId, DependsOnTaskId)
- Add UI to select dependent tasks when creating/editing
- Display dependencies on Details page
- Prevent completion if dependencies are not complete
- Show warning for circular dependencies

**Skills Practiced**: Many-to-many relationships, recursive queries, validation logic

**Hint**: Use self-referencing foreign key

---

### Task 17: Create Dashboard with Charts
**Objective**: Build a dashboard with visual statistics

**Requirements**:
- Create Dashboard/Index page
- Display task statistics as charts (use Chart.js)
- Show: Tasks by Priority (pie chart), Tasks by Category (bar chart)
- Show: Completion trend over time (line chart)
- Make it the default landing page

**Skills Practiced**: Data visualization, Chart.js, JavaScript, aggregate queries

**Hint**: Pass data to JavaScript using `Json.Serialize` in Razor

---

### Task 18: Implement Task Comments
**Objective**: Allow users to add comments to tasks

**Requirements**:
- Create Comments table (Id, TaskId, CommentText, CreatedDate, CreatedBy)
- Add comment section to Details page
- Display all comments with timestamps
- Allow editing/deleting own comments
- Use AJAX to add comments without page reload

**Skills Practiced**: AJAX, JSON responses, related data, partial views

**Hint**: Create API endpoint for comments, use fetch() in JavaScript

---

### Task 19: Add Email Notifications
**Objective**: Send email reminders for upcoming due dates

**Requirements**:
- Install mail library (MailKit or System.Net.Mail)
- Create background service to check for tasks due in 24 hours
- Send email notifications
- Add email field to user profile
- Allow users to enable/disable notifications

**Skills Practiced**: Background services, IHostedService, email integration, scheduled tasks

**Hint**: Use `BackgroundService` class and `Timer`

---

### Task 20: Implement Task Templates
**Objective**: Allow users to create and reuse task templates

**Requirements**:
- Create TaskTemplates table
- Add "Save as Template" option on Create page
- Create "Templates" page to manage templates
- Allow creating tasks from templates
- Templates should include title, description, priority, category

**Skills Practiced**: Template pattern, code reuse, complex data management

**Hint**: Copy template data to new task, preset form values

---

### Task 21: Add Task Tags System
**Objective**: Implement a tagging system for better organization

**Requirements**:
- Create Tags and TaskTags junction tables
- Add tag input to Create/Edit forms (comma-separated)
- Display tags on task cards
- Implement "filter by tag" functionality
- Show popular tags in sidebar

**Skills Practiced**: Many-to-many relationships, junction tables, string parsing

**Hint**: Use STRING_SPLIT in SQL Server or split in C#

---

### Task 22: Implement Task Recurrence
**Objective**: Allow tasks to repeat on a schedule

**Requirements**:
- Add recurrence fields (RecurrenceType, RecurrenceInterval)
- Support Daily, Weekly, Monthly recurrence
- Automatically create new task when completed
- Show "Repeating" badge on recurring tasks
- Create background service to generate recurring tasks

**Skills Practiced**: Complex business logic, background jobs, date calculations

**Hint**: Use `BackgroundService` to check for recurring tasks

---

### Task 23: Add Task Import from Excel
**Objective**: Allow bulk task import from Excel file

**Requirements**:
- Create import page with file upload
- Install EPPlus or ClosedXML library
- Parse Excel file and validate data
- Show preview before importing
- Handle errors gracefully (duplicate titles, invalid dates)
- Provide import summary

**Skills Practiced**: Excel processing, bulk operations, data validation, error handling

**Hint**: Use EPPlus NuGet package to read .xlsx files

---

### Task 24: Implement Advanced Search
**Objective**: Create a comprehensive search page with multiple filters

**Requirements**:
- Create Search/Index page
- Add filters: Priority, Category, Date Range, Completion Status
- Support combining multiple filters
- Display results count
- Add "Save Search" functionality
- Build dynamic SQL query based on selected filters

**Skills Practiced**: Dynamic SQL, complex queries, form handling, query building

**Hint**: Build WHERE clause dynamically with StringBuilder

---

### Task 25: Add Task Sharing Between Users
**Objective**: Allow users to share tasks with other users

**Requirements**:
- Create SharedTasks table (TaskId, SharedWithUserId, Permission)
- Add "Share" button on task details
- Implement permission levels (View, Edit)
- Show shared tasks in separate section
- Send notification when task is shared

**Skills Practiced**: Multi-user scenarios, permissions, notifications, complex queries

**Hint**: Use LEFT JOIN to include shared tasks in queries

---

### Task 26: Create Mobile-Responsive API Client Page
**Objective**: Build a single-page application using the API

**Requirements**:
- Create SPA page using vanilla JavaScript (no framework)
- Consume all API endpoints
- Implement full CRUD without page reloads
- Make it fully mobile responsive
- Add loading indicators and error handling
- Use modern JavaScript (async/await, fetch)

**Skills Practiced**: RESTful API consumption, AJAX, SPA concepts, async JavaScript

**Hint**: Use fetch() for all API calls, update DOM dynamically

---

### Task 27: Implement Task Priority Auto-Adjustment
**Objective**: Automatically increase priority as due date approaches

**Requirements**:
- Create background service that runs daily
- Increase priority when task is 3 days from due date
- Log priority changes in TaskHistory
- Add settings page to configure auto-adjustment rules
- Send notification when priority changes

**Skills Practiced**: Background services, business rules, automated workflows

**Hint**: Use `IHostedService` with timer for daily execution

---

### Task 28: Add Data Export Options
**Objective**: Export tasks in multiple formats

**Requirements**:
- Create Export controller
- Support CSV, JSON, and XML formats
- Add date range filter for exports
- Generate downloadable files
- Include all task data and related information

**Skills Practiced**: Multiple file formats, serialization, FileResult, format conversion

**Hint**: Use JsonSerializer for JSON, XmlSerializer for XML

---

### Task 29: Implement Task Archiving
**Objective**: Move old completed tasks to archive

**Requirements**:
- Create ArchivedTasks table
- Add archive functionality for tasks completed 90+ days ago
- Create Archive/Index page to view archived tasks
- Allow restoring from archive
- Add statistics page for archived tasks
- Use transactions for archive operations

**Skills Practiced**: Data archiving, transactions, date comparisons, data migration

**Hint**: Use INSERT INTO...SELECT for efficient archiving

---

### Task 30: Create Task Calendar View
**Objective**: Display tasks in a calendar format

**Requirements**:
- Create Calendar/Index page
- Use FullCalendar.js or similar library
- Show tasks on their due dates
- Color code by priority
- Click task to view details
- Allow drag-and-drop to change due dates
- Update database via API when dates change

**Skills Practiced**: Calendar integration, drag-and-drop, third-party libraries, AJAX updates

**Hint**: Use FullCalendar.js, handle events with API calls

---

## 📊 Evaluation Criteria

When working on these tasks, focus on:

1. **Code Quality**: Clean, readable, well-commented code
2. **Error Handling**: Proper try-catch blocks, user-friendly messages
3. **Security**: SQL injection prevention, input validation
4. **Performance**: Efficient queries, proper indexing
5. **User Experience**: Intuitive UI, responsive design
6. **Best Practices**: Following MVC pattern, DRY principle

## 🎯 Learning Path Recommendation

**Week 1-2**: Complete Junior Tasks 1-5 (Basics & Display)
**Week 3-4**: Complete Junior Tasks 6-10 (Data Operations)
**Week 5-6**: Complete Intermediate Tasks 11-15 (Advanced Features)
**Week 7-8**: Complete Intermediate Tasks 16-20 (Complex Logic)
**Week 9-10**: Complete Intermediate Tasks 21-25 (Integration)
**Week 11-12**: Complete Intermediate Tasks 26-30 (Advanced Integration)

## 💡 Tips for Success

1. Always test your changes thoroughly
2. Commit code to Git after each completed task
3. Write down what you learned from each task
4. Don't hesitate to research and learn new concepts
5. Refactor code as you learn better patterns
6. Ask for code reviews from senior developers
7. Document your changes in comments

## 📚 Additional Challenges

Once you complete all tasks, try:
- Add unit tests for DatabaseHelper methods
- Implement caching for frequently accessed data
- Add API documentation using Swagger
- Deploy the application to Azure
- Implement CI/CD pipeline
- Add performance monitoring
- Create automated integration tests

Good luck with your practice! 🚀
