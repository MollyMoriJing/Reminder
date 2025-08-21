using Avalonia.Controls;
using Avalonia.Input;
using ReminderApp.ViewModels;

namespace ReminderApp.Views
{
    /// <summary>
    /// Main window for the reminder application
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Initializes a new instance of the MainWindow
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles double-click on reminder items to open edit dialog
        /// </summary>
        private async void OnReminderDoubleClick(object sender, TappedEventArgs e)
        {
            if (DataContext is MainWindowViewModel viewModel)
            {
                await viewModel.EditReminderAsync();
            }
        }
    }
}
