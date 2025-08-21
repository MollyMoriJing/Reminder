using System;
using System.Threading.Tasks;
using ReminderApp.Models;

namespace ReminderApp.Services
{
    /// <summary>
    /// Interface for notification operations
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Requests notification permissions from the user
        /// </summary>
        /// <returns>True if permissions were granted</returns>
        Task<bool> RequestPermissionsAsync();

        /// <summary>
        /// Shows a notification for a reminder
        /// </summary>
        /// <param name="reminder">The reminder to show a notification for</param>
        /// <returns>True if notification was shown successfully</returns>
        Task<bool> ShowNotificationAsync(Reminder reminder);

        /// <summary>
        /// Schedules a notification for a future reminder
        /// </summary>
        /// <param name="reminder">The reminder to schedule</param>
        /// <returns>True if notification was scheduled successfully</returns>
        Task<bool> ScheduleNotificationAsync(Reminder reminder);

        /// <summary>
        /// Cancels a scheduled notification
        /// </summary>
        /// <param name="reminderId">The ID of the reminder whose notification to cancel</param>
        /// <returns>True if notification was cancelled successfully</returns>
        Task<bool> CancelNotificationAsync(int reminderId);

        /// <summary>
        /// Checks if notifications are enabled
        /// </summary>
        /// <returns>True if notifications are enabled</returns>
        Task<bool> AreNotificationsEnabledAsync();

        /// <summary>
        /// Plays a sound for the notification
        /// </summary>
        /// <param name="soundType">The type of sound to play</param>
        void PlayNotificationSound(NotificationSound soundType);
    }

    /// <summary>
    /// Types of notification sounds
    /// </summary>
    public enum NotificationSound
    {
        Default,
        Glass,
        Ping,
        Pop,
        Purr
    }
}
