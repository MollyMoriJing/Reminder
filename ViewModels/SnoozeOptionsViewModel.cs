using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using ReminderApp.Models;
using ReminderApp.Services;
using ReminderApp.Utils;

namespace ReminderApp.ViewModels
{
    /// <summary>
    /// ViewModel for the snooze options dialog
    /// </summary>
    public class SnoozeOptionsViewModel : ViewModelBase
    {
        private readonly IReminderService _reminderService;
        private readonly Window _window;
        private readonly Reminder _reminder;
        private bool _snooze5Minutes = false;
        private bool _snooze15Minutes = false;
        private bool _snooze1Hour = false;
        private bool _snooze3Hours = false;
        private bool _snooze1Day = false;
        private bool _snoozeCustom = false;

        /// <summary>
        /// Initializes a new instance of the SnoozeOptionsViewModel
        /// </summary>
        /// <param name="reminderService">The reminder service</param>
        /// <param name="window">The parent window</param>
        /// <param name="reminder">The reminder to snooze</param>
        public SnoozeOptionsViewModel(IReminderService reminderService, Window window, Reminder reminder)
        {
            _reminderService = reminderService;
            _window = window;
            _reminder = reminder;

            // Initialize commands
            Snooze5MinutesCommand = new RelayCommand(() => Snooze5Minutes = true);
            Snooze15MinutesCommand = new RelayCommand(() => Snooze15Minutes = true);
            Snooze1HourCommand = new RelayCommand(() => Snooze1Hour = true);
            Snooze3HoursCommand = new RelayCommand(() => Snooze3Hours = true);
            Snooze1DayCommand = new RelayCommand(() => Snooze1Day = true);
            SnoozeCustomCommand = new RelayCommand(() => SnoozeCustom = true);
            SnoozeCommand = new RelayCommand(async () => await SnoozeReminderAsync());
            CancelCommand = new RelayCommand(() => _window.Close());

            // Default to 15 minutes
            Snooze15Minutes = true;
        }

        /// <summary>
        /// Whether to snooze for 5 minutes
        /// </summary>
        public bool Snooze5Minutes
        {
            get => _snooze5Minutes;
            set
            {
                if (SetProperty(ref _snooze5Minutes, value))
                {
                    if (value) UncheckOthers();
                }
            }
        }

        /// <summary>
        /// Whether to snooze for 15 minutes
        /// </summary>
        public bool Snooze15Minutes
        {
            get => _snooze15Minutes;
            set
            {
                if (SetProperty(ref _snooze15Minutes, value))
                {
                    if (value) UncheckOthers();
                }
            }
        }

        /// <summary>
        /// Whether to snooze for 1 hour
        /// </summary>
        public bool Snooze1Hour
        {
            get => _snooze1Hour;
            set
            {
                if (SetProperty(ref _snooze1Hour, value))
                {
                    if (value) UncheckOthers();
                }
            }
        }

        /// <summary>
        /// Whether to snooze for 3 hours
        /// </summary>
        public bool Snooze3Hours
        {
            get => _snooze3Hours;
            set
            {
                if (SetProperty(ref _snooze3Hours, value))
                {
                    if (value) UncheckOthers();
                }
            }
        }

        /// <summary>
        /// Whether to snooze for 1 day
        /// </summary>
        public bool Snooze1Day
        {
            get => _snooze1Day;
            set
            {
                if (SetProperty(ref _snooze1Day, value))
                {
                    if (value) UncheckOthers();
                }
            }
        }

        /// <summary>
        /// Whether to snooze for custom time
        /// </summary>
        public bool SnoozeCustom
        {
            get => _snoozeCustom;
            set
            {
                if (SetProperty(ref _snoozeCustom, value))
                {
                    if (value) UncheckOthers();
                }
            }
        }

        /// <summary>
        /// Command to select 5 minutes snooze
        /// </summary>
        public RelayCommand Snooze5MinutesCommand { get; }

        /// <summary>
        /// Command to select 15 minutes snooze
        /// </summary>
        public RelayCommand Snooze15MinutesCommand { get; }

        /// <summary>
        /// Command to select 1 hour snooze
        /// </summary>
        public RelayCommand Snooze1HourCommand { get; }

        /// <summary>
        /// Command to select 3 hours snooze
        /// </summary>
        public RelayCommand Snooze3HoursCommand { get; }

        /// <summary>
        /// Command to select 1 day snooze
        /// </summary>
        public RelayCommand Snooze1DayCommand { get; }

        /// <summary>
        /// Command to select custom snooze
        /// </summary>
        public RelayCommand SnoozeCustomCommand { get; }

        /// <summary>
        /// Command to execute the snooze
        /// </summary>
        public RelayCommand SnoozeCommand { get; }

        /// <summary>
        /// Command to cancel the operation
        /// </summary>
        public RelayCommand CancelCommand { get; }

        /// <summary>
        /// Unchecks all other snooze options
        /// </summary>
        private void UncheckOthers()
        {
            if (!Snooze5Minutes) _snooze5Minutes = false;
            if (!Snooze15Minutes) _snooze15Minutes = false;
            if (!Snooze1Hour) _snooze1Hour = false;
            if (!Snooze3Hours) _snooze3Hours = false;
            if (!Snooze1Day) _snooze1Day = false;
            if (!SnoozeCustom) _snoozeCustom = false;
        }

        /// <summary>
        /// Executes the snooze operation
        /// </summary>
        private async Task SnoozeReminderAsync()
        {
            try
            {
                var snoozeTime = DateTime.Now;

                if (Snooze5Minutes)
                    snoozeTime = snoozeTime.AddMinutes(5);
                else if (Snooze15Minutes)
                    snoozeTime = snoozeTime.AddMinutes(15);
                else if (Snooze1Hour)
                    snoozeTime = snoozeTime.AddHours(1);
                else if (Snooze3Hours)
                    snoozeTime = snoozeTime.AddHours(3);
                else if (Snooze1Day)
                    snoozeTime = snoozeTime.AddDays(1);
                else if (SnoozeCustom)
                {
                    // For custom time, just use 1 hour as default
                    snoozeTime = snoozeTime.AddHours(1);
                }

                // Update the reminder time
                _reminder.ReminderDateTime = snoozeTime;
                await _reminderService.UpdateReminderAsync(_reminder);

                // Set the window tag to indicate success
                _window.Tag = true;
                _window.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error snoozing reminder: {ex.Message}");
                _window.Tag = false;
                _window.Close();
            }
        }
    }
}
