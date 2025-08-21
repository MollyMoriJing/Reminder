using System;
using System.Windows.Input;
using ReminderApp.ViewModels;
using ReminderApp.Utils;
using Avalonia.Controls;

namespace ReminderApp.ViewModels
{
    /// <summary>
    /// ViewModel for the delete options dialog when deleting recurring reminders
    /// </summary>
    public class DeleteOptionsViewModel : ViewModelBase
    {
        private bool _deleteThisOnly = true;
        private Window? _window;

        public DeleteOptionsViewModel()
        {
            DeleteThisOnlyCommand = new RelayCommand(() => ConfirmDelete(false));
            DeleteAllCommand = new RelayCommand(() => ConfirmDelete(true));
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
        /// Confirms the delete operation and closes the dialog
        /// </summary>
        private void ConfirmDelete(bool deleteAll)
        {
            if (_window != null)
            {
                _window.Tag = deleteAll; // true = delete all, false = delete this only
                _window.Close();
            }
        }

        /// <summary>
        /// Cancels the operation and closes the dialog
        /// </summary>
        private void Cancel()
        {
            if (_window != null)
            {
                _window.Tag = null; // Indicate cancellation
                _window.Close();
            }
        }

        /// <summary>
        /// Whether to delete only this occurrence
        /// </summary>
        public bool DeleteThisOnly
        {
            get => _deleteThisOnly;
            set => SetProperty(ref _deleteThisOnly, value);
        }

        /// <summary>
        /// Whether to delete all occurrences in the series
        /// </summary>
        public bool DeleteAll
        {
            get => !_deleteThisOnly;
            set => SetProperty(ref _deleteThisOnly, !value);
        }

        /// <summary>
        /// Command to delete based on current selection
        /// </summary>
        public ICommand DeleteCommand => new RelayCommand(() => 
        {
            var deleteAll = !DeleteThisOnly;
            ConfirmDelete(deleteAll);
        });

        /// <summary>
        /// Command to delete only this occurrence
        /// </summary>
        public ICommand DeleteThisOnlyCommand { get; }

        /// <summary>
        /// Command to delete all occurrences in the series
        /// </summary>
        public ICommand DeleteAllCommand { get; }

        /// <summary>
        /// Command to cancel the operation
        /// </summary>
        public ICommand CancelCommand { get; }
    }
}
