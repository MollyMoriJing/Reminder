using System;

namespace ReminderApp.Models
{
    /// <summary>
    /// Represents a duration option for recurring reminders
    /// </summary>
    public class DurationOption
    {
        /// <summary>
        /// Display text for the duration option
        /// </summary>
        public string DisplayText { get; set; }

        /// <summary>
        /// Number of days for this duration
        /// </summary>
        public int Days { get; set; }

        /// <summary>
        /// Initializes a new instance of the DurationOption class
        /// </summary>
        /// <param name="displayText">The display text for the duration</param>
        /// <param name="days">The number of days for this duration</param>
        public DurationOption(string displayText, int days)
        {
            DisplayText = displayText;
            Days = days;
        }

        /// <summary>
        /// Returns the display text for the duration option
        /// </summary>
        /// <returns>The display text</returns>
        public override string ToString()
        {
            return DisplayText;
        }
    }
}
