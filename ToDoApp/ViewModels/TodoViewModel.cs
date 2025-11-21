using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.ViewModels
{
    public class TodoViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _databaseService;
        private ObservableCollection<TodoItem> _todoItems;
        private string _searchText;
        private bool _showCompleted;

        public TodoViewModel()
        {
            _databaseService = new DatabaseService();
            _todoItems = new ObservableCollection<TodoItem>();

            LoadItemsCommand = new Command(async () => await LoadItems());
            AddItemCommand = new Command(async () => await AddItem());
            ToggleItemCommand = new Command<TodoItem>(async (item) => await ToggleItem(item));
            DeleteItemCommand = new Command<TodoItem>(async (item) => await DeleteItem(item));

            // Load initial data
            Task.Run(LoadItems);
        }

        public ObservableCollection<TodoItem> TodoItems
        {
            get => _todoItems;
            set
            {
                _todoItems = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public bool ShowCompleted
        {
            get => _showCompleted;
            set
            {
                _showCompleted = value;
                OnPropertyChanged();
            }
        }

        public Command LoadItemsCommand { get; }
        public Command AddItemCommand { get; }
        public Command<TodoItem> ToggleItemCommand { get; }
        public Command<TodoItem> DeleteItemCommand { get; }

        // CHANGE FROM PRIVATE TO PUBLIC
        public async Task LoadItems()
        {
            try
            {
                var items = await _databaseService.GetTodoItemsAsync();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TodoItems.Clear();
                    foreach (var item in items)
                    {
                        TodoItems.Add(item);
                    }
                });
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Failed to load items: {ex.Message}", "OK");
            }
        }

        private async Task AddItem()
        {
            try
            {
                string title = await Application.Current.MainPage.DisplayPromptAsync("New Task", "Enter task title:");

                if (!string.IsNullOrWhiteSpace(title))
                {
                    var newItem = new TodoItem
                    {
                        Title = title,
                        Description = string.Empty,
                        IsCompleted = false,
                        Priority = Priority.Medium
                    };

                    await _databaseService.SaveTodoItemAsync(newItem);
                    await LoadItems();
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Failed to add item: {ex.Message}", "OK");
            }
        }

        private async Task ToggleItem(TodoItem item)
        {
            if (item != null)
            {
                try
                {
                    await _databaseService.ToggleTodoItemAsync(item.Id);
                    await LoadItems();
                }
                catch (Exception ex)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", $"Failed to update item: {ex.Message}", "OK");
                }
            }
        }

        private async Task DeleteItem(TodoItem item)
        {
            if (item != null)
            {
                try
                {
                    bool confirm = await Application.Current.MainPage.DisplayAlert(
                        "Delete Task",
                        $"Are you sure you want to delete '{item.Title}'?",
                        "Yes", "No");

                    if (confirm)
                    {
                        await _databaseService.DeleteTodoItemAsync(item);
                        await LoadItems();
                    }
                }
                catch (Exception ex)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", $"Failed to delete item: {ex.Message}", "OK");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}