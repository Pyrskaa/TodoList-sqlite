using SQLite;
using TodoApp.Models;

namespace TodoApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        private bool _initialized = false;

        public DatabaseService()
        {
        }

        private async Task InitializeAsync()
        {
            if (_initialized)
                return;

            try
            {
                var databasePath = Path.Combine(FileSystem.AppDataDirectory, "todo.db3");
                _database = new SQLiteAsyncConnection(databasePath);

                await _database.CreateTableAsync<TodoItem>();
                _initialized = true;

                // Check if we have any items, if not add sample data
                var count = await _database.Table<TodoItem>().CountAsync();
                if (count == 0)
                {
                    await AddSampleData();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization failed: {ex.Message}");
                throw;
            }
        }

        private async Task AddSampleData()
        {
            var sampleItems = new List<TodoItem>
            {
                new TodoItem {
                    Title = "Welcome to Todo App",
                    Description = "This is a sample task",
                    IsCompleted = false,
                    CreatedDate = DateTime.Now,
                    Priority = Priority.Medium
                },
                new TodoItem {
                    Title = "Add your first task",
                    Description = "Click the + button to add a new task",
                    IsCompleted = false,
                    CreatedDate = DateTime.Now,
                    Priority = Priority.Low
                }
            };

            foreach (var item in sampleItems)
            {
                await _database.InsertAsync(item);
            }
        }

        public async Task<List<TodoItem>> GetTodoItemsAsync()
        {
            await InitializeAsync();
            return await _database.Table<TodoItem>()
                                 .OrderByDescending(x => x.CreatedDate)
                                 .ToListAsync();
        }

        public async Task<int> SaveTodoItemAsync(TodoItem item)
        {
            await InitializeAsync();
            if (item.Id != 0)
            {
                return await _database.UpdateAsync(item);
            }
            else
            {
                item.CreatedDate = DateTime.Now;
                return await _database.InsertAsync(item);
            }
        }

        public async Task<int> DeleteTodoItemAsync(TodoItem item)
        {
            await InitializeAsync();
            return await _database.DeleteAsync(item);
        }

        public async Task<int> ToggleTodoItemAsync(int id)
        {
            await InitializeAsync();
            var item = await _database.Table<TodoItem>()
                                     .Where(x => x.Id == id)
                                     .FirstOrDefaultAsync();
            if (item != null)
            {
                item.IsCompleted = !item.IsCompleted;
                return await SaveTodoItemAsync(item);
            }
            return 0;
        }
    }
}
