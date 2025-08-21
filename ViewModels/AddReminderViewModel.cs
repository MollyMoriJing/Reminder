using Avalonia.Controls;
using ReminderApp.Models;
using ReminderApp.Services;
using ReminderApp.Utils;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ReminderApp.ViewModels
{
    /// <summary>
    /// ViewModel for the add reminder dialog
    /// </summary>
    public class AddReminderViewModel : ViewModelBase
    {
        private readonly IReminderService _reminderService;
        private readonly Window _window;

        private string _title = string.Empty;
        private string _description = string.Empty;
        private DateTimeOffset _reminderDate;
        private TimeSpan _reminderTime;
        private Priority _priority = Priority.Medium;
        private string _category = string.Empty;
        private bool _isRecurring = false;
        private int _recurrenceInterval = 1;
        private int _durationValue = 30;
        private bool _isInitialized = false;

        /// <summary>
        /// Initializes a new instance of the AddReminderViewModel
        /// </summary>
        /// <param name="reminderService">The reminder service</param>
        /// <param name="window">The parent window</param>
        public AddReminderViewModel(IReminderService reminderService, Window window)
        {
            _reminderService = reminderService;
            _window = window;

            // Initialize date and time to current system time
            var now = DateTime.Now;
            _reminderDate = new DateTimeOffset(now);
            _reminderTime = now.TimeOfDay.Add(TimeSpan.FromMinutes(30));
            
            // Set default values for required fields
            _title = "New Reminder";
            _category = "Work";
            
            Console.WriteLine($"AddReminderViewModel initialized with:");
            Console.WriteLine($"  Date: {_reminderDate}");
            Console.WriteLine($"  Time: {_reminderTime}");
            Console.WriteLine($"  Combined: {ReminderDateTime}");
            Console.WriteLine($"  Title: {_title}");
            Console.WriteLine($"  Category: {_category}");
            
            // Test property access
            Console.WriteLine($"Property access test:");
            Console.WriteLine($"  ReminderDate property: {ReminderDate}");
            Console.WriteLine($"  ReminderTime property: {ReminderTime}");
            Console.WriteLine($"  ReminderDateTime property: {ReminderDateTime}");

            // Initialize commands
            SaveCommand = new RelayCommand(async () => await SaveReminderAsync(), () => CanSave());
            CancelCommand = new RelayCommand(() => {
                _window.Tag = false;
                _window.Close();
            });
            
            // Trigger property change notifications to update command states
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(Category));
            OnPropertyChanged(nameof(ReminderDate));
            OnPropertyChanged(nameof(ReminderTime));
            OnPropertyChanged(nameof(ReminderDateTime));
            
            // Mark as initialized after all properties are set
            _isInitialized = true;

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


        }

        /// <summary>
        /// Title of the reminder
        /// </summary>
        public string Title
        {
            get => _title;
            set 
            { 
                SetProperty(ref _title, value);
                // Update command states when title changes
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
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
            get 
            { 
                Console.WriteLine($"ReminderDate get: {_reminderDate}");
                return _reminderDate;
            }
            set 
            { 
                Console.WriteLine($"ReminderDate set to: {value}");
                SetProperty(ref _reminderDate, value);
                // Update command states when date changes
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// Time for the reminder
        /// </summary>
        public TimeSpan ReminderTime
        {
            get 
            { 
                Console.WriteLine($"ReminderTime get: {_reminderTime}");
                return _reminderTime;
            }
            set 
            { 
                // Prevent setting to default TimeSpan (00:00:00) if we have valid data
                if (value == default(TimeSpan) && _reminderTime != default(TimeSpan))
                {
                    Console.WriteLine($"Preventing TimePicker from overwriting valid time {_reminderTime} with default {value}");
                    return;
                }
                
                // Prevent setting to default if we're already initialized and have valid data
                if (value == default(TimeSpan) && _isInitialized && !string.IsNullOrEmpty(_title))
                {
                    Console.WriteLine($"Preventing TimePicker from setting default time after initialization");
                    return;
                }
                
                Console.WriteLine($"ReminderTime set to: {value}");
                SetProperty(ref _reminderTime, value);
                // Update command states when time changes
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// Combined date and time for the reminder
        /// </summary>
        public DateTime ReminderDateTime 
        {
            get
            {
                var dateOnly = _reminderDate.LocalDateTime.Date;
                var result = dateOnly.Add(_reminderTime);
                Console.WriteLine($"ReminderDateTime get: {result} (from Date: {_reminderDate}, Time: {_reminderTime})");
                return result;
            }
        }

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
            set 
            { 
                SetProperty(ref _category, value);
                // Update command states when category changes
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// Whether the reminder is recurring
        /// </summary>
        public bool IsRecurring
        {
            get => _isRecurring;
            set => SetProperty(ref _isRecurring, value);
        }

        // RecurrenceType selection removed in simplified UX

        /// <summary>
        /// Available categories
        /// </summary>
        public ObservableCollection<string> Categories { get; }



        /// <summary>
        /// Command to save the reminder
        /// </summary>
        public ICommand SaveCommand { get; }

        /// <summary>
        /// Command to cancel the operation
        /// </summary>
        public ICommand CancelCommand { get; }

        /// <summary>
        /// Saves the reminder
        /// </summary>
        private async Task SaveReminderAsync()
        {
            try
            {
                Console.WriteLine("SaveReminderAsync called");
                
                if (!CanSave())
                {
                    Console.WriteLine("CanSave returned false, cannot save");
                    return;
                }

                if (_reminderDate == default(DateTime) || _reminderTime == default(TimeSpan))
                {
                    Console.WriteLine("Date or time is default value, cannot save reminder");
                    return;
                }

                Console.WriteLine($"Creating reminder with:");
                Console.WriteLine($"  Title: {Title}");
                Console.WriteLine($"  Description: {Description}");
                Console.WriteLine($"  ReminderDateTime: {ReminderDateTime}");
                Console.WriteLine($"  Priority: {Priority}");
                Console.WriteLine($"  Category: {Category}");

                var reminder = new Reminder
                {
                    Title = Title.Trim(),
                    Description = Description.Trim(),
                    ReminderDateTime = ReminderDateTime,
                    Priority = Priority,
                    Category = Category.Trim(),
                    IsRecurring = IsRecurring,
                    RecurrenceType = IsRecurring ? RecurrenceType.Daily : RecurrenceType.None,
                    RecurrenceInterval = IsRecurring ? RecurrenceInterval : 1,
                    RecurrenceEndDate = IsRecurring ? ReminderDateTime.AddDays(DurationValue) : null,
                    MaxOccurrences = IsRecurring ? Math.Max(1, DurationValue / RecurrenceInterval) : null
                };

                Console.WriteLine("Saving reminder to database...");
                await _reminderService.AddReminderAsync(reminder);
                Console.WriteLine("Reminder saved successfully, setting window result to true");
                _window.Tag = true;
                _window.Close();
            }
            catch (Exception ex)
            {
                // In a real app, you'd show a proper error dialog
                Console.WriteLine($"Error saving reminder: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Checks if the reminder can be saved
        /// </summary>
        /// <returns>True if the reminder can be saved</returns>
        private bool CanSave()
        {
            var titleValid = !string.IsNullOrWhiteSpace(Title);
            var dateValid = _reminderDate != default(DateTimeOffset);
            var timeValid = _reminderTime != default(TimeSpan);
            var futureValid = ReminderDateTime > DateTime.Now;
            var categoryValid = !string.IsNullOrWhiteSpace(Category);

            Console.WriteLine($"CanSave validation:");
            Console.WriteLine($"  Title valid: {titleValid} (Title: '{Title}')");
            Console.WriteLine($"  Date valid: {dateValid} (Date: {_reminderDate})");
            Console.WriteLine($"  Time valid: {timeValid} (Time: {_reminderTime})");
            Console.WriteLine($"  Future valid: {futureValid} (ReminderDateTime: {ReminderDateTime})");
            Console.WriteLine($"  Category valid: {categoryValid} (Category: '{Category}')");

            var canSave = titleValid && dateValid && timeValid && futureValid && categoryValid;
            Console.WriteLine($"  Overall result: {canSave}");
            
            return canSave;
        }

        /// <summary>
        /// Priority levels for selection
        /// </summary>
        public ObservableCollection<Priority> PriorityLevels { get; } = new()
        {
            Priority.Low,
            Priority.Medium,
            Priority.High,
            Priority.Urgent
        };

        // RecurrenceTypes list removed in simplified UX

        /// <summary>
        /// Gets or sets the recurrence interval
        /// </summary>
        public int RecurrenceInterval
        {
            get => _recurrenceInterval;
            set => SetProperty(ref _recurrenceInterval, value);
        }

        /// <summary>
        /// Gets or sets the duration value
        /// </summary>
        public int DurationValue
        {
            get => _durationValue;
            set => SetProperty(ref _durationValue, value);
        }
    }
}
