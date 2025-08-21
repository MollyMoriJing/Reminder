using Avalonia.Controls;
using ReminderApp.Utils;
using System.Windows.Input;
using System;

namespace ReminderApp.ViewModels
{
    /// <summary>
    /// ViewModel for the delete confirmation dialog
    /// </summary>
    public class DeleteConfirmationViewModel : ViewModelBase
    {
        private Window _window;
        private readonly string _reminderTitle;

        /// <summary>
        /// Initializes a new instance of the DeleteConfirmationViewModel
        /// </summary>
        /// <param name="reminderTitle">The title of the reminder to be deleted</param>
        public DeleteConfirmationViewModel(string reminderTitle)
        {
            _reminderTitle = reminderTitle;
            _window = null!; // Will be set when the dialog is shown

            // Initialize commands
            ConfirmDeleteCommand = new RelayCommand(() => ConfirmDelete());
            CancelCommand = new RelayCommand(() => Cancel());
        }

        /// <summary>
        /// Sets the window reference for this view model
        /// </summary>
        /// <param name="window">The window instance</param>
        public void SetWindow(Window window)
        {
            _window = window;
        }

        /// <summary>
        /// Gets the title of the reminder to be deleted
        /// </summary>
        public string ReminderTitle => _reminderTitle;

        /// <summary>
        /// Gets the confirmation message
        /// </summary>
        public string ConfirmationMessage => $"Are you sure you want to delete '{_reminderTitle}'?";

        /// <summary>
        /// Command to confirm deletion
        /// </summary>
        public ICommand ConfirmDeleteCommand { get; }

        /// <summary>
        /// Command to cancel deletion
        /// </summary>
        public ICommand CancelCommand { get; }

        /// <summary>
        /// Confirms the deletion and closes the dialog
        /// </summary>
        private void ConfirmDelete()
        {
            Console.WriteLine("DeleteConfirmationViewModel: ConfirmDelete called");
            if (_window != null)
            {
                _window.Tag = true; // Indicate success
                Console.WriteLine("DeleteConfirmationViewModel: Set window.Tag = true (confirm)");
                _window.Close();
            }
            else
            {
                Console.WriteLine("DeleteConfirmationViewModel: ERROR - _window is null in ConfirmDelete");
            }
        }

        /// <summary>
        /// Cancels the deletion and closes the dialog
        /// </summary>
        private void Cancel()
        {
            Console.WriteLine("DeleteConfirmationViewModel: Cancel called");
            if (_window != null)
            {
                _window.Tag = false; // Indicate cancellation
                Console.WriteLine("DeleteConfirmationViewModel: Set window.Tag = false (cancel)");
                _window.Close();
            }
            else
            {
                Console.WriteLine("DeleteConfirmationViewModel: ERROR - _window is null in Cancel");
            }
        }
    }
}
