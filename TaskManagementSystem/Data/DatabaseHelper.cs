using System.Data;
using System.Data.SqlClient;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        public List<TaskItem> GetAllTasks()
        {
            var tasks = new List<TaskItem>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Title, Description, IsCompleted, CreatedDate, DueDate, Priority, Category FROM Tasks ORDER BY CreatedDate DESC";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        tasks.Add(new TaskItem
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                            IsCompleted = reader.GetBoolean(3),
                            CreatedDate = reader.GetDateTime(4),
                            DueDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                            Priority = reader.GetString(6),
                            Category = reader.GetString(7)
                        });
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            return tasks;
        }

        public TaskItem? GetTaskById(int id)
        {
            TaskItem? task = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Title, Description, IsCompleted, CreatedDate, DueDate, Priority, Category FROM Tasks WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        task = new TaskItem
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                            IsCompleted = reader.GetBoolean(3),
                            CreatedDate = reader.GetDateTime(4),
                            DueDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                            Priority = reader.GetString(6),
                            Category = reader.GetString(7)
                        };
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            return task;
        }

        public bool CreateTask(TaskItem task)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Tasks (Title, Description, IsCompleted, CreatedDate, DueDate, Priority, Category) 
                                VALUES (@Title, @Description, @IsCompleted, @CreatedDate, @DueDate, @Priority, @Category)";
                
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Title", task.Title);
                command.Parameters.AddWithValue("@Description", task.Description ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IsCompleted", task.IsCompleted);
                command.Parameters.AddWithValue("@CreatedDate", task.CreatedDate);
                command.Parameters.AddWithValue("@DueDate", task.DueDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Priority", task.Priority);
                command.Parameters.AddWithValue("@Category", task.Category);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    return false;
                }
            }
        }

        public bool UpdateTask(TaskItem task)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Tasks 
                                SET Title = @Title, 
                                    Description = @Description, 
                                    IsCompleted = @IsCompleted, 
                                    DueDate = @DueDate, 
                                    Priority = @Priority, 
                                    Category = @Category 
                                WHERE Id = @Id";
                
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", task.Id);
                command.Parameters.AddWithValue("@Title", task.Title);
                command.Parameters.AddWithValue("@Description", task.Description ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IsCompleted", task.IsCompleted);
                command.Parameters.AddWithValue("@DueDate", task.DueDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Priority", task.Priority);
                command.Parameters.AddWithValue("@Category", task.Category);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    return false;
                }
            }
        }

        public bool DeleteTask(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Tasks WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    return false;
                }
            }
        }

        public bool ToggleTaskCompletion(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Tasks SET IsCompleted = ~IsCompleted WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    return false;
                }
            }
        }

        public void InitializeDatabase()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string createTableQuery = @"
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
                            Category NVARCHAR(100) NOT NULL DEFAULT 'General'
                        )
                    END";

                SqlCommand command = new SqlCommand(createTableQuery, connection);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    Console.WriteLine("Database initialized successfully");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error initializing database: {ex.Message}");
                }
            }
        }
    }
}
