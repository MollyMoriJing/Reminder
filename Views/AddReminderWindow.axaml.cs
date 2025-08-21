using Avalonia.Controls;
using System;

namespace ReminderApp.Views
{
    /// <summary>
    /// Window for adding new reminders
    /// </summary>
    public partial class AddReminderWindow : Window
    {
        /// <summary>
        /// Initializes a new instance of the AddReminderWindow
        /// </summary>
        public AddReminderWindow()
        {
            InitializeComponent();
            
            // Handle window closing to ensure proper result
            this.Closing += OnWindowClosing;
        }
        
        private void OnWindowClosing(object? sender, WindowClosingEventArgs e)
        {
            // If the window is closing without a specific result, set it to false
            if (this.DataContext is ViewModels.AddReminderViewModel viewModel)
            {
                // Only set result if it hasn't been set yet
                if (this.Tag == null)
                {
                    this.Tag = false;
                }
            }
        }
    }
}
