-- Task Management System Database Setup Script
-- Run this script in SQL Server Management Studio or Azure Data Studio

-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'TaskManagementDB')
BEGIN
    CREATE DATABASE TaskManagementDB;
END
GO

USE TaskManagementDB;
GO

-- Create Tasks Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks')
BEGIN
    CREATE TABLE Tasks (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Title NVARCHAR(200) NOT NULL,
        Description NVARCHAR(1000),
        IsCompleted BIT NOT NULL DEFAULT 0,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        DueDate DATETIME NULL,
        Priority NVARCHAR(50) NOT NULL DEFAULT 'Medium',
        Category NVARCHAR(100) NOT NULL DEFAULT 'General',
        CONSTRAINT CK_Priority CHECK (Priority IN ('Low', 'Medium', 'High'))
    );
END
GO

-- Create Index for better query performance
CREATE NONCLUSTERED INDEX IX_Tasks_IsCompleted ON Tasks(IsCompleted);
CREATE NONCLUSTERED INDEX IX_Tasks_Priority ON Tasks(Priority);
CREATE NONCLUSTERED INDEX IX_Tasks_Category ON Tasks(Category);
CREATE NONCLUSTERED INDEX IX_Tasks_DueDate ON Tasks(DueDate);
GO

-- Insert Sample Data
INSERT INTO Tasks (Title, Description, IsCompleted, CreatedDate, DueDate, Priority, Category)
VALUES 
    ('Complete project documentation', 'Write comprehensive documentation for the Task Management System', 0, GETDATE(), DATEADD(day, 7, GETDATE()), 'High', 'Work'),
    ('Review pull requests', 'Review and approve pending pull requests from the team', 0, GETDATE(), DATEADD(day, 2, GETDATE()), 'Medium', 'Work'),
    ('Update resume', 'Update resume with recent projects and skills', 0, GETDATE(), DATEADD(day, 14, GETDATE()), 'Low', 'Personal'),
    ('Buy groceries', 'Get milk, eggs, bread, and vegetables', 0, GETDATE(), DATEADD(day, 1, GETDATE()), 'Medium', 'Personal'),
    ('Schedule team meeting', 'Organize quarterly planning meeting', 1, DATEADD(day, -2, GETDATE()), DATEADD(day, -1, GETDATE()), 'High', 'Work'),
    ('Learn new technology', 'Complete online course on React', 0, GETDATE(), DATEADD(day, 30, GETDATE()), 'Medium', 'Learning'),
    ('Fix reported bugs', 'Address critical bugs in production', 0, GETDATE(), DATEADD(day, 3, GETDATE()), 'High', 'Work'),
    ('Plan vacation', 'Research and book summer vacation', 0, GETDATE(), DATEADD(day, 60, GETDATE()), 'Low', 'Personal'),
    ('Backup important files', 'Create backup of project files and documents', 1, DATEADD(day, -1, GETDATE()), DATEADD(day, -1, GETDATE()), 'Medium', 'Work'),
    ('Exercise routine', 'Start morning exercise routine', 0, GETDATE(), DATEADD(day, 1, GETDATE()), 'Medium', 'Health');
GO

-- Create Views for common queries
CREATE OR ALTER VIEW vw_PendingTasks
AS
SELECT Id, Title, Description, CreatedDate, DueDate, Priority, Category
FROM Tasks
WHERE IsCompleted = 0;
GO

CREATE OR ALTER VIEW vw_OverdueTasks
AS
SELECT Id, Title, Description, CreatedDate, DueDate, Priority, Category
FROM Tasks
WHERE IsCompleted = 0 AND DueDate < GETDATE();
GO

CREATE OR ALTER VIEW vw_HighPriorityTasks
AS
SELECT Id, Title, Description, IsCompleted, CreatedDate, DueDate, Category
FROM Tasks
WHERE Priority = 'High' AND IsCompleted = 0;
GO

-- Create Stored Procedures
CREATE OR ALTER PROCEDURE sp_GetTasksByCategory
    @Category NVARCHAR(100)
AS
BEGIN
    SELECT Id, Title, Description, IsCompleted, CreatedDate, DueDate, Priority, Category
    FROM Tasks
    WHERE Category = @Category
    ORDER BY CreatedDate DESC;
END
GO

CREATE OR ALTER PROCEDURE sp_GetTaskStatistics
AS
BEGIN
    SELECT 
        COUNT(*) as TotalTasks,
        SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END) as CompletedTasks,
        SUM(CASE WHEN IsCompleted = 0 THEN 1 ELSE 0 END) as PendingTasks,
        SUM(CASE WHEN IsCompleted = 0 AND DueDate < GETDATE() THEN 1 ELSE 0 END) as OverdueTasks,
        SUM(CASE WHEN Priority = 'High' THEN 1 ELSE 0 END) as HighPriorityTasks,
        SUM(CASE WHEN Priority = 'Medium' THEN 1 ELSE 0 END) as MediumPriorityTasks,
        SUM(CASE WHEN Priority = 'Low' THEN 1 ELSE 0 END) as LowPriorityTasks
    FROM Tasks;
END
GO

-- Create Function to calculate task completion percentage
CREATE OR ALTER FUNCTION fn_GetCompletionPercentage()
RETURNS DECIMAL(5,2)
AS
BEGIN
    DECLARE @TotalTasks INT;
    DECLARE @CompletedTasks INT;
    DECLARE @Percentage DECIMAL(5,2);
    
    SELECT @TotalTasks = COUNT(*) FROM Tasks;
    SELECT @CompletedTasks = COUNT(*) FROM Tasks WHERE IsCompleted = 1;
    
    IF @TotalTasks = 0
        SET @Percentage = 0;
    ELSE
        SET @Percentage = (@CompletedTasks * 100.0) / @TotalTasks;
    
    RETURN @Percentage;
END
GO

-- Test the function
SELECT dbo.fn_GetCompletionPercentage() as CompletionPercentage;
GO

-- Test the stored procedures
EXEC sp_GetTaskStatistics;
GO

PRINT 'Database setup completed successfully!';
PRINT 'Total tasks: ' + CAST((SELECT COUNT(*) FROM Tasks) AS NVARCHAR(10));
GO
