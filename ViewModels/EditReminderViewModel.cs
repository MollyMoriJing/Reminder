using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using ReminderApp.Models;
using ReminderApp.Services;
using ReminderApp.Utils;
using ReminderApp.ViewModels;
using ReminderApp.Views;

namespace ReminderApp.ViewModels
{
    /// <summary>
    /// ViewModel for the edit reminder dialog
    /// </summary>
    public class EditReminderViewModel : ViewModelBase
    {
        private readonly IReminderService _reminderService;
        private readonly Window _window;
        private readonly Reminder _originalReminder;

        private string _title = string.Empty;
        private string _description = string.Empty;
        private DateTimeOffset _reminderDate;
        private TimeSpan _reminderTime;
        private Priority _priority = Priority.Medium;
        private string _category = string.Empty;
        private bool _isRecurring = false;
        private int _recurrenceInterval = 1;
        private bool _editAllInSeries = false;
        private DurationOption? _selectedDuration;

        /// <summary>
        /// Initializes a new instance of the EditReminderViewModel
        /// </summary>
        /// <param name="reminderService">The reminder service</param>
        /// <param name="window">The parent window</param>
        /// <param name="reminder">The reminder to edit</param>
        public EditReminderViewModel(IReminderService reminderService, Window window, Reminder reminder)
        {
            _reminderService = reminderService;
            _window = window;
            _originalReminder = reminder;

            // Set properties from the reminder
            Title = reminder.Title;
            Description = reminder.Description;
            ReminderDate = new DateTimeOffset(reminder.ReminderDateTime);
            ReminderTime = reminder.ReminderDateTime.TimeOfDay;
            Priority = reminder.Priority;
            Category = reminder.Category;
            IsRecurring = reminder.IsRecurring;
            RecurrenceInterval = reminder.RecurrenceInterval;

            // Initialize commands
            SaveCommand = new RelayCommand(async () => await SaveReminderAsync());
            CancelCommand = new RelayCommand(() => _window.Close());
            DeleteCommand = new RelayCommand(async () => await DeleteReminderAsync());

            // Initialize categories
            Categories = new ObservableCollection<string>
            {
                "Work",
                "Personal",
                "Health",
                "Finance",
                "Social",
                "Education",
                "Other"
            };

            // Initialize priority levels
            PriorityLevels = new ObservableCollection<Priority>
            {
                Priority.Low,
                Priority.Medium,
                Priority.High,
                Priority.Urgent
            };

            // Initialize duration options
            DurationOptions = new ObservableCollection<DurationOption>
            {
                new DurationOption("1 Day", 1),
                new DurationOption("1 Week", 7),
                new DurationOption("1 Month", 30),
                new DurationOption("1 Year", 365)
            };

            // Set default selected duration
            if (_originalReminder != null && _originalReminder.IsRecurring)
            {
                // For existing recurring reminders, find the closest duration match
                // First try to find an exact match
                var exactMatch = DurationOptions.FirstOrDefault(d => d.Days == _recurrenceInterval);
                if (exactMatch != null)
                {
                    SelectedDuration = exactMatch;
                }
                else
                {
                    // Find the closest match
                    var closestDuration = DurationOptions
                        .OrderBy(d => Math.Abs(d.Days - _recurrenceInterval))
                        .FirstOrDefault();
                    SelectedDuration = closestDuration ?? DurationOptions[2]; // Default to 1 Month
                }
                
                Console.WriteLine($"Initialized recurring reminder - Interval: {_recurrenceInterval}, Selected Duration: {SelectedDuration?.DisplayText}");
            }
            else
            {
                // For non-recurring reminders, default to 1 Month
                SelectedDuration = DurationOptions[2];
                Console.WriteLine("Initialized non-recurring reminder");
            }
        }

        /// <summary>
        /// Title of the reminder
        /// </summary>
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <summary>
        /// Description of the reminder
        /// </summary>
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        /// <summary>
        /// Date for the reminder
        /// </summary>
        public DateTimeOffset ReminderDate
        {
            get => _reminderDate;
            set 
            { 
                // Prevent setting to default if we have valid data
                if (value == default(DateTimeOffset) && _reminderDate != default(DateTimeOffset))
                {
                    return;
                }
                SetProperty(ref _reminderDate, value);
            }
        }

        /// <summary>
        /// Time for the reminder
        /// </summary>
        public TimeSpan ReminderTime
        {
            get => _reminderTime;
            set 
            { 
                // Prevent setting to default TimeSpan (00:00:00) if we have valid data
                if (value == default(TimeSpan) && _reminderTime != default(TimeSpan))
                {
                    return;
                }
                SetProperty(ref _reminderTime, value);
            }
        }

        /// <summary>
        /// Combined date and time for the reminder
        /// </summary>
        public DateTime ReminderDateTime 
            => _reminderDate.LocalDateTime.Date.Add(ReminderTime);

        /// <summary>
        /// Priority level of the reminder
        /// </summary>
        public Priority Priority
        {
            get => _priority;
            set => SetProperty(ref _priority, value);
        }

        /// <summary>
        /// Category of the reminder
        /// </summary>
        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value);
        }

        /// <summary>
        /// Whether the reminder is recurring
        /// </summary>
        public bool IsRecurring
        {
            get => _isRecurring;
            set => SetProperty(ref _isRecurring, value);
        }

        /// <summary>
        /// The interval between recurring reminders
        /// </summary>
        public int RecurrenceInterval
        {
            get => _recurrenceInterval;
            set => SetProperty(ref _recurrenceInterval, value);
        }

        /// <summary>
        /// Whether to edit all events in the series
        /// </summary>
        public bool EditAllInSeries
        {
            get => _editAllInSeries;
            set => SetProperty(ref _editAllInSeries, value);
        }

        /// <summary>
        /// Available categories
        /// </summary>
        public ObservableCollection<string> Categories { get; }

        /// <summary>
        /// Available priority levels
        /// </summary>
        public ObservableCollection<Priority> PriorityLevels { get; }

        /// <summary>
        /// Available duration options for recurring events
        /// </summary>
        public ObservableCollection<DurationOption> DurationOptions { get; }

        /// <summary>
        /// Selected duration option
        /// </summary>
        public DurationOption? SelectedDuration
        {
            get => _selectedDuration;
            set => SetProperty(ref _selectedDuration, value);
        }

        /// <summary>
        /// Command to save the edited reminder
        /// </summary>
        public ICommand SaveCommand { get; }

        /// <summary>
        /// Command to cancel editing
        /// </summary>
        public ICommand CancelCommand { get; }

        /// <summary>
        /// Command to delete the reminder
        /// </summary>
        public ICommand DeleteCommand { get; }

        /// <summary>
        /// Saves the edited reminder
        /// </summary>
        private async Task SaveReminderAsync()
        {
            try
            {
                if (!CanSave())
                {
                    return;
                }

                // Update the original reminder with new values
                _originalReminder.Title = Title;
                _originalReminder.Description = Description;
                _originalReminder.ReminderDateTime = ReminderDateTime;
                _originalReminder.Priority = Priority;
                _originalReminder.Category = Category;
                _originalReminder.IsRecurring = IsRecurring;
                _originalReminder.RecurrenceInterval = RecurrenceInterval;

                // Update recurring properties if this is a recurring reminder
                if (IsRecurring && SelectedDuration != null)
                {
                    _originalReminder.RecurrenceType = RecurrenceType.Daily; // Always use Daily for simplicity
                    Console.WriteLine($"Setting recurring properties - Interval: {RecurrenceInterval}, Duration: {SelectedDuration.DisplayText} ({SelectedDuration.Days} days)");
                }
                else if (!IsRecurring)
                {
                    _originalReminder.RecurrenceType = RecurrenceType.None;
                    _originalReminder.RecurringGroupId = null;
                    Console.WriteLine("Removing recurring properties");
                }

                bool success = false;

                try
                {
                    if (IsRecurring && _originalReminder.IsRecurring && _originalReminder.RecurringGroupId.HasValue)
                    {
                        // Show edit options dialog for recurring reminders
                        var editOptions = new EditOptionsViewModel();

                        var editOptionsDialog = new EditOptionsDialog
                        {
                            DataContext = editOptions
                        };

                        editOptions.SetWindow(editOptionsDialog);
                        await editOptionsDialog.ShowDialog(_window);
                        
                        // Check the dialog result
                        var editThisOnly = editOptionsDialog.Tag as bool? == true;
                        EditAllInSeries = !editThisOnly;
                        
                        if (editOptionsDialog.Tag == null)
                        {
                            return; // User cancelled
                        }

                        if (EditAllInSeries)
                        {
                            // Update all events in the series
                            Console.WriteLine("Updating all events in recurring series...");
                            var result = await _reminderService.UpdateRecurringGroupAsync(_originalReminder.RecurringGroupId.Value, _originalReminder);
                            success = result; // UpdateRecurringGroupAsync returns bool
                        }
                        else
                        {
                            // Update only this event
                            Console.WriteLine("Updating single event in recurring series...");
                            var result = await _reminderService.UpdateReminderAsync(_originalReminder);
                            success = result != null; // UpdateReminderAsync returns Reminder or null
                        }
                    }
                    else if (IsRecurring && !_originalReminder.IsRecurring)
                    {
                        // Convert to recurring - always use Daily recurrence with custom interval
                        Console.WriteLine("Converting single reminder to recurring...");
                        var result = await _reminderService.ConvertToRecurringAsync(_originalReminder, RecurrenceType.Daily, RecurrenceInterval);
                        success = result; // ConvertToRecurringAsync returns bool
                    }
                    else if (!IsRecurring && _originalReminder.IsRecurring)
                    {
                        // Remove from recurring group
                        Console.WriteLine("Removing reminder from recurring group...");
                        var result = await _reminderService.RemoveFromRecurringGroupAsync(_originalReminder.Id);
                        success = result; // RemoveFromRecurringGroupAsync returns bool
                    }
                    else
                    {
                        // Regular update
                        Console.WriteLine("Updating single reminder...");
                        var result = await _reminderService.UpdateReminderAsync(_originalReminder);
                        success = result != null; // UpdateReminderAsync returns Reminder or null
                    }

                    if (success)
                    {
                        Console.WriteLine("Save successful, closing window");
                        _window.Tag = true; // Indicate success
                        _window.Close();
                    }
                    else
                    {
                        Console.WriteLine("Save failed");
                        // In a real app, you'd show an error dialog here
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during save: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    // In a real app, you'd show a proper error dialog
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving reminder: {ex.Message}");
                // In a real app, you'd show a proper error dialog
            }
        }

        /// <summary>
        /// Deletes the reminder
        /// </summary>
        private async Task DeleteReminderAsync()
        {
            try
            {
                Console.WriteLine($"DeleteReminderAsync called for reminder: {_originalReminder.Title}");
                
                // Show confirmation dialog first
                var confirmed = await ShowDeleteConfirmationDialog();
                if (!confirmed)
                {
                    Console.WriteLine("Delete cancelled by user");
                    return;
                }

                Console.WriteLine("Delete confirmed by user, proceeding with deletion...");

                bool success = false;
                string errorMessage = string.Empty;
                bool deleteAllInSeries = false;

                try
                {
                    if (_originalReminder.IsRecurring && _originalReminder.RecurringGroupId.HasValue)
                    {
                        // Show delete options dialog for recurring reminders
                        Console.WriteLine("Showing delete options dialog for recurring reminder...");
                        var deleteOptions = new DeleteOptionsViewModel();
                        var deleteOptionsDialog = new DeleteOptionsDialog { DataContext = deleteOptions };
                        
                        deleteOptions.SetWindow(deleteOptionsDialog);
                        await deleteOptionsDialog.ShowDialog(_window);
                        
                        // Check the dialog result
                        deleteAllInSeries = deleteOptionsDialog.Tag as bool? == true;
                        if (deleteOptionsDialog.Tag == null)
                        {
                            Console.WriteLine("Delete options cancelled by user");
                            return; // User cancelled
                        }

                        if (deleteAllInSeries)
                        {
                            Console.WriteLine("User chose to delete entire recurring series...");
                            success = await _reminderService.DeleteRecurringGroupAsync(_originalReminder.RecurringGroupId.Value);
                            if (success)
                            {
                                Console.WriteLine("Successfully deleted entire recurring reminder series");
                            }
                            else
                            {
                                errorMessage = "Failed to delete entire recurring reminder series";
                            }
                        }
                        else
                        {
                            Console.WriteLine("User chose to delete single instance only...");
                            success = await _reminderService.DeleteRecurringInstanceAsync(_originalReminder.Id);
                            if (success)
                            {
                                Console.WriteLine("Successfully deleted single recurring instance");
                            }
                            else
                            {
                                errorMessage = "Failed to delete single recurring instance";
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Deleting single reminder...");
                        success = await _reminderService.DeleteReminderAsync(_originalReminder.Id);
                        if (success)
                        {
                            Console.WriteLine("Successfully deleted single reminder");
                        }
                        else
                        {
                            errorMessage = "Failed to delete reminder";
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during deletion: {ex.Message}");
                    errorMessage = $"Error during deletion: {ex.Message}";
                    success = false;
                }

                if (success)
                {
                    Console.WriteLine("Delete successful, closing window");
                    _window.Tag = true; // Indicate deletion was successful
                    _window.Close();
                }
                else
                {
                    Console.WriteLine($"Delete failed: {errorMessage}");
                    // In a real app, you'd show an error dialog here
                    // For now, we'll just log the error
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteReminderAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                // In a real app, you'd show a proper error dialog
            }
        }

        /// <summary>
        /// Shows the delete confirmation dialog
        /// </summary>
        private async Task<bool> ShowDeleteConfirmationDialog()
        {
            try
            {
                Console.WriteLine("Showing delete confirmation dialog...");
                
                var deleteConfirmation = new DeleteConfirmationViewModel(_originalReminder.Title);
                var deleteConfirmationDialog = new DeleteConfirmationDialog
                {
                    DataContext = deleteConfirmation
                };

                // Set the window reference in the view model
                deleteConfirmation.SetWindow(deleteConfirmationDialog);

                // Get the main window from the application
                var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
                    ? desktop.MainWindow
                    : null;

                if (mainWindow != null)
                {
                    Console.WriteLine("Main window found, showing dialog...");
                    await deleteConfirmationDialog.ShowDialog(mainWindow);
                    
                    // Check the dialog tag for result
                    var result = deleteConfirmationDialog.Tag as bool? == true;
                    Console.WriteLine($"Delete confirmation dialog result: {result}");
                    return result;
                }
                else
                {
                    Console.WriteLine("ERROR: Main window not found, cannot show dialog");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error showing delete confirmation dialog: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Checks if the reminder can be saved
        /// </summary>
        /// <returns>True if the reminder can be saved</returns>
        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Title) && 
                   _reminderDate != default(DateTimeOffset) &&
                   _reminderTime != default(TimeSpan) &&
                   ReminderDateTime > DateTime.Now &&
                   !string.IsNullOrWhiteSpace(Category);
        }
    }
}
