using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ReminderApp.Models;

namespace ReminderApp.Services
{
    /// <summary>
    /// Interface for the reminder checker service that runs in the background
    /// </summary>
    public interface IReminderCheckerService
    {
        /// <summary>
        /// Starts the reminder checking service
        /// </summary>
        Task StartAsync();

        /// <summary>
        /// Stops the reminder checking service
        /// </summary>
        Task StopAsync();

        /// <summary>
        /// Checks for due reminders immediately
        /// </summary>
        /// <returns>List of due reminders</returns>
        Task<List<Reminder>> CheckForDueRemindersAsync();

        /// <summary>
        /// Event raised when a reminder is due
        /// </summary>
        event EventHandler<ReminderDueEventArgs> ReminderDue;

        /// <summary>
        /// Gets whether the service is running
        /// </summary>
        bool IsRunning { get; }
    }

    /// <summary>
    /// Event arguments for when a reminder is due
    /// </summary>
    public class ReminderDueEventArgs : EventArgs
    {
        /// <summary>
        /// The reminder that is due
        /// </summary>
        public Reminder Reminder { get; }

        /// <summary>
        /// Initializes a new instance of ReminderDueEventArgs
        /// </summary>
        /// <param name="reminder">The reminder that is due</param>
        public ReminderDueEventArgs(Reminder reminder)
        {
            Reminder = reminder;
        }
    }
}
