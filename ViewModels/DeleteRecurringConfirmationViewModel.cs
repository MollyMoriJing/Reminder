using Avalonia.Controls;
using ReminderApp.Models;
using ReminderApp.Utils;
using System.Windows.Input;

namespace ReminderApp.ViewModels
{
    public class DeleteRecurringConfirmationViewModel : ViewModelBase
    {
        private readonly Window _window;
        private readonly Reminder _reminder;
        private bool _deleteSingleEvent = true;
        private bool _deleteEntireSeries = false;

        public DeleteRecurringConfirmationViewModel(Reminder reminder, Window window)
        {
            _reminder = reminder;
            _window = window;

            CancelCommand = new RelayCommand(() => {
                _window.Tag = false;
                _window.Close();
            });

            ConfirmDeleteCommand = new RelayCommand(() => {
                _window.Tag = new DeleteOptions
                {
                    DeleteEntireSeries = DeleteEntireSeries
                };
                _window.Close();
            });
        }

        public string ConfirmationMessage
        {
            get
            {
                if (_reminder.IsRecurring)
                {
                    return $"Are you sure you want to delete '{_reminder.Title}'?\n\nThis is a recurring reminder. You can choose to delete just this occurrence or the entire series.";
                }
                else
                {
                    return $"Are you sure you want to delete '{_reminder.Title}'?\n\nThis action cannot be undone.";
                }
            }
        }

        public bool DeleteSingleEvent
        {
            get => _deleteSingleEvent;
            set
            {
                if (SetProperty(ref _deleteSingleEvent, value))
                {
                    if (value)
                    {
                        DeleteEntireSeries = false;
                    }
                }
            }
        }

        public bool DeleteEntireSeries
        {
            get => _deleteEntireSeries;
            set
            {
                if (SetProperty(ref _deleteEntireSeries, value))
                {
                    if (value)
                    {
                        DeleteSingleEvent = false;
                    }
                }
            }
        }

        public ICommand CancelCommand { get; }
        public ICommand ConfirmDeleteCommand { get; }
    }

    public class DeleteOptions
    {
        public bool DeleteEntireSeries { get; set; }
    }
}
