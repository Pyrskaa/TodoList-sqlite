using TodoApp.ViewModels;

namespace TodoApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            try
            {
                BindingContext = new TodoViewModel();
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", $"Failed to initialize: {ex.Message}", "OK");
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Refresh data when page appears
            if (BindingContext is TodoViewModel viewModel)
            {
                Task.Run(viewModel.LoadItems);
            }
        }
    }
}