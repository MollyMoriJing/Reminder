using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using ReminderApp.Models;

namespace ReminderApp.Services
{
    /// <summary>
    /// macOS-specific notification service implementation
    /// </summary>
    public class MacOSNotificationService : INotificationService
    {
        private readonly Dictionary<int, string> _scheduledNotificationIds = new();

        /// <summary>
        /// Requests notification permissions from the user
        /// </summary>
        /// <returns>True if permissions were granted</returns>
        public async Task<bool> RequestPermissionsAsync()
        {
            try
            {
                // On macOS, we'll use a simple approach since UserNotifications framework
                // requires additional setup. For now, we'll assume permissions are granted.
                // In a production app, you'd implement proper UserNotifications integration.
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Shows a notification for a reminder
        /// </summary>
        /// <param name="reminder">The reminder to show a notification for</param>
        /// <returns>True if notification was shown successfully</returns>
        public async Task<bool> ShowNotificationAsync(Reminder reminder)
        {
            try
            {
                // Play notification sound
                PlayNotificationSound(NotificationSound.Default);

                // On macOS, we'll use the native notification system
                // This is a simplified implementation - in production you'd use UserNotifications
                var title = reminder.Title;
                var message = reminder.Description;
                var priority = reminder.Priority.ToString();

                // For now, we'll just log the notification
                Console.WriteLine($"NOTIFICATION: {title} - {message} (Priority: {priority})");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Schedules a notification for a future reminder
        /// </summary>
        /// <param name="reminder">The reminder to schedule</param>
        /// <returns>True if notification was scheduled successfully</returns>
        public async Task<bool> ScheduleNotificationAsync(Reminder reminder)
        {
            try
            {
                var notificationId = Guid.NewGuid().ToString();
                _scheduledNotificationIds[reminder.Id] = notificationId;

                // In a production app, you'd schedule this with UserNotifications framework
                // For now, we'll just store the ID for cancellation purposes
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Cancels a scheduled notification
        /// </summary>
        /// <param name="reminderId">The ID of the reminder whose notification to cancel</param>
        /// <returns>True if notification was cancelled successfully</returns>
        public async Task<bool> CancelNotificationAsync(int reminderId)
        {
            try
            {
                if (_scheduledNotificationIds.ContainsKey(reminderId))
                {
                    _scheduledNotificationIds.Remove(reminderId);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if notifications are enabled
        /// </summary>
        /// <returns>True if notifications are enabled</returns>
        public async Task<bool> AreNotificationsEnabledAsync()
        {
            // For now, assume notifications are enabled
            // In production, check UserNotifications authorization status
            return true;
        }

        /// <summary>
        /// Plays a notification sound
        /// </summary>
        /// <param name="soundType">The type of sound to play</param>
        public void PlayNotificationSound(NotificationSound soundType)
        {
            try
            {
                // On macOS, we can use the afplay command to play system sounds
                var soundFile = GetSoundFilePath(soundType);
                if (!string.IsNullOrEmpty(soundFile))
                {
                    // Use afplay to play the sound asynchronously
                    var process = new System.Diagnostics.Process
                    {
                        StartInfo = new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = "afplay",
                            Arguments = soundFile,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        }
                    };
                    process.Start();
                }
            }
            catch (Exception)
            {
                // If sound playback fails, just continue silently
            }
        }

        /// <summary>
        /// Gets the file path for a notification sound
        /// </summary>
        /// <param name="soundType">The type of sound</param>
        /// <returns>The file path for the sound</returns>
        private string GetSoundFilePath(NotificationSound soundType)
        {
            var systemSoundsPath = "/System/Library/Sounds";
            
            return soundType switch
            {
                NotificationSound.Glass => Path.Combine(systemSoundsPath, "Glass.aiff"),
                NotificationSound.Ping => Path.Combine(systemSoundsPath, "Ping.aiff"),
                NotificationSound.Pop => Path.Combine(systemSoundsPath, "Pop.aiff"),
                NotificationSound.Purr => Path.Combine(systemSoundsPath, "Purr.aiff"),
                _ => Path.Combine(systemSoundsPath, "Glass.aiff") // Default sound
            };
        }
    }
}
