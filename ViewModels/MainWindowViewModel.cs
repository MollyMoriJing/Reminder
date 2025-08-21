using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using ReminderApp.Models;
using ReminderApp.Services;
using ReminderApp.Views;
using ReminderApp.Utils;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Threading;
using System.Diagnostics;

namespace ReminderApp.ViewModels
{
    /// <summary>
    /// ViewModel for the main window
    /// </summary>
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly IReminderService _reminderService;
        private readonly INotificationService _notificationService;
        private readonly IReminderCheckerService _reminderCheckerService;
        private readonly Timer _countdownTimer;

        private ObservableCollection<Reminder> _reminders = new();
        private ObservableCollection<Reminder> _todayReminders = new();
        private ObservableCollection<Reminder> _upcomingReminders = new();
        private Reminder? _selectedReminder;
        private string _searchText = string.Empty;
        private string _selectedCategory = "All";
        private string _selectedPriority = "All";
        private bool _showCompleted = false;

        /// <summary>
        /// Initializes a new instance of the MainWindowViewModel
        /// </summary>
        public MainWindowViewModel()
        {
            try
            {
                // Initialize services (in a real app, this would come from DI container)
                var context = new Data.ReminderDbContext();
                context.EnsureDatabaseCreated();
                Console.WriteLine("Database initialized successfully");
                
                _reminderService = new ReminderService(context);
                _notificationService = new MacOSNotificationService();
                _reminderCheckerService = new ReminderCheckerService(_reminderService, _notificationService);
                Console.WriteLine("Services initialized successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing services: {ex.Message}");
                throw;
            }

            // Initialize commands
            AddReminderCommand = new RelayCommand(async () => 
            {
                Console.WriteLine("AddReminderCommand executed!");
                await AddReminderAsync();
            });
            SelectReminderCommand = new RelayCommand<Reminder>(reminder => SelectReminder(reminder));
            EditReminderCommand = new RelayCommand(async () => await EditReminderAsync(), () => SelectedReminder != null);
            DeleteReminderCommand = new RelayCommand(async () => await DeleteReminderAsync(), () => SelectedReminder != null);
            MarkCompletedCommand = new RelayCommand(async () => await MarkCompletedAsync(), () => SelectedReminder != null);
            UndoCompletedCommand = new RelayCommand(async () => await UndoCompletedAsync(), () => SelectedReminder != null);
            SnoozeCommand = new RelayCommand(async () => await SnoozeReminderAsync(), () => SelectedReminder != null);
            RefreshCommand = new RelayCommand(async () => await RefreshRemindersAsync());
            SearchCommand = new RelayCommand(async () => await SearchRemindersAsync());

            // Initialize categories
            Categories = new ObservableCollection<string> { "All" };
            var defaultCategories = new[] { "Work", "Personal", "Health", "Finance", "Social", "Education", "Other" };
            foreach (var category in defaultCategories)
            {
                Categories.Add(category);
            }

            // Load initial data first
            _ = Task.Run(async () => await RefreshRemindersAsync());

            // Start the reminder checker service after initial load
            _ = Task.Run(async () =>
            {
                await Task.Delay(1000); // Wait for initial load to complete
                await _reminderCheckerService.StartAsync();
                _reminderCheckerService.ReminderDue += OnReminderDue;
            });

            // Start countdown timer to update every minute
            _countdownTimer = new Timer(_ => UpdateCountdown(), null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
        }

        /// <summary>
        /// Updates the countdown display
        /// </summary>
        private void UpdateCountdown()
        {
            // Trigger UI refresh for countdown properties
            OnPropertyChanged(nameof(Reminders));
        }

        /// <summary>
        /// All reminders
        /// </summary>
        public ObservableCollection<Reminder> Reminders
        {
            get => _reminders;
            set => SetProperty(ref _reminders, value);
        }

        /// <summary>
        /// Reminders due today
        /// </summary>
        public ObservableCollection<Reminder> TodayReminders
        {
            get => _todayReminders;
            set => SetProperty(ref _todayReminders, value);
        }

        /// <summary>
        /// Upcoming reminders
        /// </summary>
        public ObservableCollection<Reminder> UpcomingReminders
        {
            get => _upcomingReminders;
            set => SetProperty(ref _upcomingReminders, value);
        }

        /// <summary>
        /// Currently selected reminder
        /// </summary>
        public Reminder? SelectedReminder
        {
            get => _selectedReminder;
            set 
            {
                if (SetProperty(ref _selectedReminder, value))
                {
                    // Notify all commands that depend on SelectedReminder to re-evaluate their CanExecute state
                    RaiseCanExecuteChangedForDependentCommands();
                }
            }
        }

        /// <summary>
        /// Search text for filtering reminders
        /// </summary>
        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        /// <summary>
        /// Selected category for filtering
        /// </summary>
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                {
                    _ = Task.Run(async () => await FilterRemindersAsync());
                }
            }
        }

        /// <summary>
        /// Selected priority for filtering
        /// </summary>
        public string SelectedPriority
        {
            get => _selectedPriority;
            set
            {
                if (SetProperty(ref _selectedPriority, value))
                {
                    _ = Task.Run(async () => await FilterRemindersAsync());
                }
            }
        }

        /// <summary>
        /// Whether to show completed reminders
        /// </summary>
        public bool ShowCompleted
        {
            get => _showCompleted;
            set
            {
                if (SetProperty(ref _showCompleted, value))
                {
                    _ = Task.Run(async () => await FilterRemindersAsync());
                }
            }
        }

        /// <summary>
        /// Available categories
        /// </summary>
        public ObservableCollection<string> Categories { get; }

        /// <summary>
        /// Available priority levels for filtering (including "All" option)
        /// </summary>
        public ObservableCollection<string> PriorityLevels { get; } = new()
        {
            "All",
            "Low",
            "Medium", 
            "High",
            "Urgent"
        };

        /// <summary>
        /// Command to add a new reminder
        /// </summary>
        public ICommand AddReminderCommand { get; }
        
        /// <summary>
        /// Command to select a reminder
        /// </summary>
        public ICommand SelectReminderCommand { get; }

        /// <summary>
        /// Command to edit the selected reminder
        /// </summary>
        public ICommand EditReminderCommand { get; }

        /// <summary>
        /// Command to delete the selected reminder
        /// </summary>
        public ICommand DeleteReminderCommand { get; }

        /// <summary>
        /// Command to mark the selected reminder as completed
        /// </summary>
        public ICommand MarkCompletedCommand { get; }

        /// <summary>
        /// Command to undo completion and mark reminder as pending
        /// </summary>
        public ICommand UndoCompletedCommand { get; }

        /// <summary>
        /// Command to snooze the selected reminder
        /// </summary>
        public ICommand SnoozeCommand { get; }

        /// <summary>
        /// Command to refresh the reminder list
        /// </summary>
        public ICommand RefreshCommand { get; }

        /// <summary>
        /// Command to search reminders
        /// </summary>
        public ICommand SearchCommand { get; }

        /// <summary>
        /// Selects a reminder
        /// </summary>
        private void SelectReminder(Reminder? reminder)
        {
            if (reminder == null) return;
            
            Console.WriteLine($"SelectReminder called with: {reminder.Title}");
            
            // Simply set the selected reminder without modifying the model
            SelectedReminder = reminder;
            
            Console.WriteLine($"SelectedReminder is now: {SelectedReminder?.Title}");
        }
        
        /// <summary>
        /// Raises CanExecuteChanged for all commands that depend on SelectedReminder
        /// </summary>
        private void RaiseCanExecuteChangedForDependentCommands()
        {
            Console.WriteLine($"RaiseCanExecuteChangedForDependentCommands called. SelectedReminder: {SelectedReminder?.Title ?? "null"}");
            
            // Cast commands to RelayCommand to access RaiseCanExecuteChanged
            if (EditReminderCommand is RelayCommand editCmd) 
            {
                editCmd.RaiseCanExecuteChanged();
                Console.WriteLine($"EditReminderCommand CanExecute: {editCmd.CanExecute(null)}");
            }
            if (DeleteReminderCommand is RelayCommand deleteCmd) 
            {
                deleteCmd.RaiseCanExecuteChanged();
                Console.WriteLine($"DeleteReminderCommand CanExecute: {deleteCmd.CanExecute(null)}");
            }
            if (MarkCompletedCommand is RelayCommand completeCmd) 
            {
                completeCmd.RaiseCanExecuteChanged();
                Console.WriteLine($"MarkCompletedCommand CanExecute: {completeCmd.CanExecute(null)}");
            }
            if (SnoozeCommand is RelayCommand snoozeCmd) 
            {
                snoozeCmd.RaiseCanExecuteChanged();
                Console.WriteLine($"SnoozeCommand CanExecute: {snoozeCmd.CanExecute(null)}");
            }
        }
        
        /// <summary>
        /// Adds a new reminder
        /// </summary>
        private async Task AddReminderAsync()
        {
            try
            {
                Console.WriteLine("AddReminderAsync called - creating window...");
                var window = new AddReminderWindow();
                Console.WriteLine("Window created successfully");
                
                var viewModel = new AddReminderViewModel(_reminderService, window);
                window.DataContext = viewModel;
                Console.WriteLine("ViewModel set successfully");

                // Get the main window from the application lifetime
                var mainWindow = GetMainWindow();
                Console.WriteLine($"Main window found: {mainWindow != null}");
                
                if (mainWindow == null)
                {
                    Console.WriteLine("ERROR: Main window is null, cannot show dialog");
                    return;
                }
                
                                    // Show the window as a dialog
                    Console.WriteLine("Attempting to show dialog...");
                    var result = await window.ShowDialog<bool?>(mainWindow);
                    Console.WriteLine($"Dialog result: {result}");
                    
                    // Check both the dialog result and the window tag
                    var success = result == true || window.Tag as bool? == true;
                    Console.WriteLine($"Success determined: {success} (Dialog result: {result}, Window tag: {window.Tag})");
                    
                    if (success)
                    {
                        await RefreshRemindersAsync();
                    }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding reminder: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Gets the main window from the application
        /// </summary>
        /// <returns>The main window or null if not found</returns>
        private Window? GetMainWindow()
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                return desktop.MainWindow;
            }
            return null;
        }

        /// <summary>
        /// Edits the selected reminder
        /// </summary>
        private async Task EditReminderAsync()
        {
            if (SelectedReminder == null) return;

            try
            {
                Console.WriteLine($"EditReminderAsync called for: {SelectedReminder.Title}");
                
                var window = new EditReminderWindow();
                var viewModel = new EditReminderViewModel(_reminderService, window, SelectedReminder);
                window.DataContext = viewModel;

                // Get the main window and show the dialog
                var mainWindow = GetMainWindow();
                if (mainWindow == null)
                {
                    Console.WriteLine("ERROR: Main window is null, cannot show dialog");
                    return;
                }
                
                Console.WriteLine("Showing edit dialog...");
                var result = await window.ShowDialog<bool?>(mainWindow);
                Console.WriteLine($"Edit dialog result: {result}");
                Console.WriteLine($"Edit dialog tag: {window.Tag}");
                
                // Check both the dialog result and the window tag
                var success = result == true || window.Tag as bool? == true;
                Console.WriteLine($"Edit success: {success}");
                
                if (success)
                {
                    Console.WriteLine("Refreshing reminders after edit...");
                    await RefreshRemindersAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error editing reminder: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Deletes the selected reminder
        /// </summary>
        private async Task DeleteReminderAsync()
        {
            if (SelectedReminder == null) return;

            try
            {
                // Show confirmation dialog
                var result = await ShowDeleteConfirmationDialog();
                if (result)
                {
                    await _reminderService.DeleteReminderAsync(SelectedReminder.Id);
                    SelectedReminder = null; // Clear selection
                    await RefreshRemindersAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting reminder: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Shows a delete confirmation dialog
        /// </summary>
        /// <returns>True if user confirms deletion</returns>
        private async Task<bool> ShowDeleteConfirmationDialog()
        {
            try
            {
                var dialog = new DeleteConfirmationDialog();
                var viewModel = new DeleteConfirmationViewModel(SelectedReminder?.Title ?? "Unknown");
                dialog.DataContext = viewModel;
                
                // Get the main window and show the dialog
                var mainWindow = GetMainWindow();
                if (mainWindow == null)
                {
                    Console.WriteLine("ERROR: Main window is null, cannot show delete dialog");
                    return false;
                }
                
                var result = await dialog.ShowDialog<bool?>(mainWindow);
                return result == true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error showing delete confirmation dialog: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Marks the selected reminder as completed
        /// </summary>
        private async Task MarkCompletedAsync()
        {
            if (SelectedReminder == null) return;

            try
            {
                await _reminderService.MarkAsCompletedAsync(SelectedReminder.Id);
                await RefreshRemindersAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error marking reminder as completed: {ex.Message}");
            }
        }

        /// <summary>
        /// Undoes completion and marks the selected reminder as pending
        /// </summary>
        private async Task UndoCompletedAsync()
        {
            Console.WriteLine($"UndoCompletedAsync called for reminder: {SelectedReminder?.Title ?? "null"}");
            
            if (SelectedReminder == null) 
            {
                Console.WriteLine("ERROR: SelectedReminder is null, cannot undo");
                return;
            }

            try
            {
                Console.WriteLine($"Calling service to undo completion for reminder ID: {SelectedReminder.Id}");
                var success = await _reminderService.UndoCompletedAsync(SelectedReminder.Id);
                Console.WriteLine($"Service undo result: {success}");
                
                if (success)
                {
                    Console.WriteLine("Undo successful, refreshing reminders...");
                    await RefreshRemindersAsync();
                    Console.WriteLine("Reminders refreshed after undo");
                }
                else
                {
                    Console.WriteLine("ERROR: Service returned false for undo operation");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error undoing completion: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Snoozes the selected reminder
        /// </summary>
        private async Task SnoozeReminderAsync()
        {
            if (SelectedReminder == null) return;

            try
            {
                Console.WriteLine($"SnoozeReminderAsync called for: {SelectedReminder.Title}");
                Console.WriteLine($"Current reminder time: {SelectedReminder.ReminderDateTime}");
                
                // Show snooze options dialog
                var window = new SnoozeOptionsDialog();
                var viewModel = new SnoozeOptionsViewModel(_reminderService, window, SelectedReminder);
                window.DataContext = viewModel;

                // Get the main window and show the dialog
                var mainWindow = GetMainWindow();
                if (mainWindow == null)
                {
                    Console.WriteLine("ERROR: Main window is null, cannot show dialog");
                    return;
                }

                Console.WriteLine("Showing snooze options dialog...");
                var result = await window.ShowDialog<bool?>(mainWindow);
                Console.WriteLine($"Snooze dialog result: {result}");
                Console.WriteLine($"Snooze dialog tag: {window.Tag}");
                
                // Check both the dialog result and the window tag
                var success = result == true || window.Tag as bool? == true;
                Console.WriteLine($"Snooze success: {success}");
                
                if (success)
                {
                    Console.WriteLine("Refreshing reminders after snooze...");
                    await RefreshRemindersAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error snoozing reminder: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Refreshes the reminder list
        /// </summary>
        private async Task RefreshRemindersAsync()
        {
            try
            {
                var allReminders = await _reminderService.GetAllRemindersAsync();
                var todayReminders = await _reminderService.GetTodayRemindersAsync();
                var upcomingReminders = await _reminderService.GetUpcomingRemindersAsync();

                Console.WriteLine($"RefreshRemindersAsync: Loaded {allReminders.Count} total reminders");
                Console.WriteLine($"RefreshRemindersAsync: Loaded {todayReminders.Count} today reminders");
                Console.WriteLine($"RefreshRemindersAsync: Loaded {upcomingReminders.Count} upcoming reminders");

                // Sort reminders chronologically (earliest first)
                var sortedReminders = allReminders
                    .OrderBy(r => r.ReminderDateTime)
                    .ToList();

                Reminders = new ObservableCollection<Reminder>(sortedReminders);
                TodayReminders = new ObservableCollection<Reminder>(todayReminders.OrderBy(r => r.ReminderDateTime));
                UpcomingReminders = new ObservableCollection<Reminder>(upcomingReminders.OrderBy(r => r.ReminderDateTime));

                Console.WriteLine($"RefreshRemindersAsync: Set Reminders collection with {Reminders.Count} items");
                Console.WriteLine($"RefreshRemindersAsync: Set TodayReminders collection with {TodayReminders.Count} items");
                Console.WriteLine($"RefreshRemindersAsync: Set UpcomingReminders collection with {UpcomingReminders.Count} items");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error refreshing reminders: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Filters reminders based on current criteria
        /// </summary>
        private async Task FilterRemindersAsync()
        {
            try
            {
                var allReminders = await _reminderService.GetAllRemindersAsync();
                var filteredReminders = allReminders.AsEnumerable();

                // Apply category filter
                if (SelectedCategory != "All")
                {
                    filteredReminders = filteredReminders.Where(r => r.Category == SelectedCategory);
                }

                // Apply priority filter
                if (SelectedPriority != "All")
                {
                    if (Enum.TryParse<Priority>(SelectedPriority, out var priority))
                    {
                        filteredReminders = filteredReminders.Where(r => r.Priority == priority);
                    }
                }

                // Apply completed filter
                if (!ShowCompleted)
                {
                    filteredReminders = filteredReminders.Where(r => !r.IsCompleted);
                }

                // Apply search filter
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    var searchTerm = SearchText.ToLower();
                    filteredReminders = filteredReminders.Where(r =>
                        r.Title.ToLower().Contains(searchTerm) ||
                        r.Description.ToLower().Contains(searchTerm) ||
                        r.Category.ToLower().Contains(searchTerm));
                }

                Reminders = new ObservableCollection<Reminder>(filteredReminders.OrderBy(r => r.ReminderDateTime));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error filtering reminders: {ex.Message}");
            }
        }

        /// <summary>
        /// Searches reminders based on the search text
        /// </summary>
        private async Task SearchRemindersAsync()
        {
            await FilterRemindersAsync();
        }

        /// <summary>
        /// Handles when a reminder is due
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <param name="e">The event arguments</param>
        private void OnReminderDue(object? sender, ReminderDueEventArgs e)
        {
            // In a real app, you might want to show a more prominent notification
            // or bring the window to the front
            Console.WriteLine($"Reminder due: {e.Reminder.Title}");
        }
    }
}
