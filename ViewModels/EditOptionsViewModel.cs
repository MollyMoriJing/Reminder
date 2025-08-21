using System;
using Avalonia.Controls;
using ReminderApp.Utils;

namespace ReminderApp.ViewModels
{
    /// <summary>
    /// ViewModel for the edit options dialog when editing recurring reminders
    /// </summary>
    public class EditOptionsViewModel : ViewModelBase
    {
        private bool _editThisOnly = true;
        private bool _editAll = false;

        /// <summary>
        /// Initializes a new instance of the EditOptionsViewModel
        /// </summary>
        public EditOptionsViewModel()
        {
            EditThisOnlyCommand = new RelayCommand(() => EditThisOnly = true);
            EditAllCommand = new RelayCommand(() => EditAll = true);
            CancelCommand = new RelayCommand(() => { });
        }

        /// <summary>
        /// Whether to edit this event only
        /// </summary>
        public bool EditThisOnly
        {
            get => _editThisOnly;
            set
            {
                if (SetProperty(ref _editThisOnly, value))
                {
                    if (value)
                        _editAll = false;
                }
            }
        }

        /// <summary>
        /// Whether to edit all events in the series
        /// </summary>
        public bool EditAll
        {
            get => _editAll;
            set
            {
                if (SetProperty(ref _editAll, value))
                {
                    if (value)
                        _editThisOnly = false;
                }
            }
        }

        /// <summary>
        /// Command to select edit this event only
        /// </summary>
        public RelayCommand EditThisOnlyCommand { get; }

        /// <summary>
        /// Command to select edit all events
        /// </summary>
        public RelayCommand EditAllCommand { get; }

        /// <summary>
        /// Command to cancel the operation
        /// </summary>
        public RelayCommand CancelCommand { get; }

        /// <summary>
        /// Sets the window reference for the ViewModel
        /// </summary>
        /// <param name="window">The window to set</param>
        public void SetWindow(Window window)
        {
            // This method is called by the parent ViewModel to set the window reference
            // It's used to access the window's Tag property for dialog results
        }
    }
}
