using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ReminderApp.Models;

namespace ReminderApp.Services
{
    /// <summary>
    /// Implementation of the reminder checker service that runs in the background
    /// </summary>
    public class ReminderCheckerService : IReminderCheckerService
    {
        private readonly IReminderService _reminderService;
        private readonly INotificationService _notificationService;
        private System.Threading.Timer? _timer;
        private bool _isRunning;

        /// <summary>
        /// Initializes a new instance of the ReminderCheckerService
        /// </summary>
        /// <param name="reminderService">The reminder service</param>
        /// <param name="notificationService">The notification service</param>
        public ReminderCheckerService(IReminderService reminderService, INotificationService notificationService)
        {
            _reminderService = reminderService;
            _notificationService = notificationService;
        }

        /// <summary>
        /// Event raised when a reminder is due
        /// </summary>
        public event EventHandler<ReminderDueEventArgs>? ReminderDue;

        /// <summary>
        /// Gets whether the service is running
        /// </summary>
        public bool IsRunning => _isRunning;

        /// <summary>
        /// Starts the reminder checking service
        /// </summary>
        public async Task StartAsync()
        {
            if (_isRunning)
                return;

            _isRunning = true;

            // Check for due reminders immediately
            await CheckForDueRemindersAsync();

            // Start the timer to check every 5 minutes instead of every minute to reduce database load
            _timer = new System.Threading.Timer(async _ => await CheckForDueRemindersAsync(), null, TimeSpan.Zero, TimeSpan.FromMinutes(5));
        }

        /// <summary>
        /// Stops the reminder checking service
        /// </summary>
        public async Task StopAsync()
        {
            if (!_isRunning)
                return;

            _isRunning = false;
            _timer?.Dispose();
            _timer = null;
        }

        /// <summary>
        /// Checks for due reminders immediately
        /// </summary>
        /// <returns>List of due reminders</returns>
        public async Task<List<Reminder>> CheckForDueRemindersAsync()
        {
            try
            {
                var now = DateTime.Now;
                var allReminders = await _reminderService.GetAllRemindersAsync();

                var dueReminders = allReminders
                    .Where(r => !r.IsCompleted && 
                               r.ReminderDateTime <= now)
                    .ToList();

                foreach (var reminder in dueReminders)
                {
                    // Raise the event
                    ReminderDue?.Invoke(this, new ReminderDueEventArgs(reminder));

                    // Show notification
                    await _notificationService.ShowNotificationAsync(reminder);
                }

                return dueReminders;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking for due reminders: {ex.Message}");
                return new List<Reminder>();
            }
        }
    }
}
