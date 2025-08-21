using System;
using System.ComponentModel.DataAnnotations;

namespace ReminderApp.Models
{
    /// <summary>
    /// Represents a reminder item with all necessary properties for management and display
    /// </summary>
    public class Reminder
    {
        /// <summary>
        /// Unique identifier for the reminder
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Title or short description of the reminder
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Detailed description of the reminder
        /// </summary>
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Date and time when the reminder should trigger
        /// </summary>
        [Required]
        public DateTime ReminderDateTime { get; set; }

        /// <summary>
        /// Priority level of the reminder
        /// </summary>
        public Priority Priority { get; set; } = Priority.Medium;

        /// <summary>
        /// Category or tag for organizing reminders
        /// </summary>
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Whether the reminder has been completed
        /// </summary>
        public bool IsCompleted { get; set; } = false;

        /// <summary>
        /// Whether the reminder is recurring
        /// </summary>
        public bool IsRecurring { get; set; } = false;

        /// <summary>
        /// Recurrence pattern (daily, weekly, monthly, etc.)
        /// </summary>
        public RecurrenceType RecurrenceType { get; set; } = RecurrenceType.None;

        /// <summary>
        /// Recurrence interval (every X days/weeks/months)
        /// </summary>
        public int RecurrenceInterval { get; set; } = 1;

        /// <summary>
        /// Groups related recurring reminders together
        /// </summary>
        public int? RecurringGroupId { get; set; }

        /// <summary>
        /// When the recurring series should end
        /// </summary>
        public DateTime? RecurrenceEndDate { get; set; }

        /// <summary>
        /// Maximum number of occurrences for this recurring series
        /// </summary>
        public int? MaxOccurrences { get; set; }

        /// <summary>
        /// Whether this is the original/master recurring reminder
        /// </summary>
        public bool IsOriginalRecurring { get; set; } = false;

        /// <summary>
        /// Current occurrence number (1-based)
        /// </summary>
        public int OccurrenceNumber { get; set; } = 1;

        /// <summary>
        /// Gets the recurring indicator text
        /// </summary>
        public string RecurringIndicator
        {
            get
            {
                if (!IsRecurring) return string.Empty;
                
                return RecurrenceType switch
                {
                    RecurrenceType.Daily => "🔄 Daily",
                    RecurrenceType.Weekly => "🔄 Weekly",
                    RecurrenceType.BiWeekly => "🔄 Bi-weekly",
                    RecurrenceType.Monthly => "🔄 Monthly",
                    RecurrenceType.Custom => $"🔄 Every {RecurrenceInterval} days",
                    _ => "🔄 Recurring"
                };
            }
        }
        
        /// <summary>
        /// When the reminder was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// When the reminder was last modified
        /// </summary>
        public DateTime ModifiedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Gets a formatted string for the reminder date and time
        /// </summary>
        public string FormattedDateTime => ReminderDateTime.ToString("MMM dd, yyyy HH:mm");

        /// <summary>
        /// Gets whether the reminder is overdue
        /// </summary>
        public bool IsOverdue => !IsCompleted && ReminderDateTime < DateTime.Now;

        /// <summary>
        /// Gets whether the reminder is due today
        /// </summary>
        public bool IsDueToday => ReminderDateTime.Date == DateTime.Today;

        /// <summary>
        /// Gets whether the reminder is due soon (within 1 hour)
        /// </summary>
        public bool IsDueSoon => !IsCompleted && 
                                ReminderDateTime > DateTime.Now && 
                                ReminderDateTime <= DateTime.Now.AddHours(1);

        /// <summary>
        /// Gets the countdown text for the reminder
        /// </summary>
        public string CountdownText
        {
            get
            {
                if (IsCompleted) return "Completed";
                if (IsOverdue) return $"Overdue by {Math.Abs((DateTime.Now - ReminderDateTime).Days)} days";
                
                var timeUntil = ReminderDateTime - DateTime.Now;
                var days = (int)timeUntil.TotalDays;
                var hours = (int)timeUntil.TotalHours % 24;
                var minutes = (int)timeUntil.TotalMinutes % 60;

                if (days > 0)
                {
                    if (days == 1) return "Tomorrow";
                    return $"{days} days";
                }
                else if (hours > 0)
                {
                    return $"{hours} hours";
                }
                else if (minutes > 0)
                {
                    return $"{minutes} minutes";
                }
                else
                {
                    return "Due now";
                }
            }
        }

        /// <summary>
        /// Gets the status of the reminder
        /// </summary>
        public string Status
        {
            get
            {
                if (IsCompleted) return "Completed";
                if (IsOverdue) return "Overdue";
                if (IsDueToday) return "Today";
                if (IsDueSoon) return "Soon";
                return "Pending";
            }
        }

        /// <summary>
        /// Gets the formatted time only
        /// </summary>
        public string FormattedTime => ReminderDateTime.ToString("h:mm tt");

        /// <summary>
        /// Gets the formatted date only
        /// </summary>
        public string FormattedDate => ReminderDateTime.ToString("yyyy-MM-dd");
    }

    /// <summary>
    /// Priority levels for reminders
    /// </summary>
    public enum Priority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Urgent = 3
    }

    /// <summary>
    /// Recurrence types for reminders
    /// </summary>
    public enum RecurrenceType
    {
        None = 0,
        Daily = 1,
        Weekly = 2,
        BiWeekly = 3,
        Monthly = 4,
        Yearly = 5,
        Custom = 6
    }

    /// <summary>
    /// Duration types for recurring reminders
    /// </summary>
    public enum DurationType
    {
        Days = 0,
        Months = 1,
        Occurrences = 2,
        EndDate = 3,
        NoEnd = 4,
        FifteenDays = 5,
        OneMonth = 6,
        TwoMonths = 7,
        ThreeMonths = 8,
        SixMonths = 9,
        OneYear = 10
    }
}
