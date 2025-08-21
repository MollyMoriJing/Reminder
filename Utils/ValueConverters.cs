using Avalonia.Data.Converters;
using Avalonia.Media;
using ReminderApp.Models;
using System;
using System.Globalization;

namespace ReminderApp.Utils
{
    /// <summary>
    /// Converts Priority enum to appropriate background color
    /// </summary>
    public class PriorityToColorConverter : IValueConverter
    {
        public static readonly PriorityToColorConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Priority priority)
            {
                return priority switch
                {
                    Priority.Low => new SolidColorBrush(Color.Parse("#C8E6C8")),      // Soft Green
                    Priority.Medium => new SolidColorBrush(Color.Parse("#F5E6A3")),    // Soft Yellow
                    Priority.High => new SolidColorBrush(Color.Parse("#F5D5B8")),      // Soft Peach
                    Priority.Urgent => new SolidColorBrush(Color.Parse("#F2C2C2")),    // Soft Pink
                    _ => new SolidColorBrush(Color.Parse("#E0D0E0"))                  // Light Mauve Gray
                };
            }
            return new SolidColorBrush(Color.Parse("#E0D0E0"));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts Status string to appropriate background color
    /// </summary>
    public class StatusToColorConverter : IValueConverter
    {
        public static readonly StatusToColorConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "Completed" => new SolidColorBrush(Color.Parse("#C8E6C8")),       // Soft Green
                    "Overdue" => new SolidColorBrush(Color.Parse("#F2C2C2")),         // Soft Pink
                    "Today" => new SolidColorBrush(Color.Parse("#B8D4F0")),           // Soft Blue
                    "Soon" => new SolidColorBrush(Color.Parse("#F5D5B8")),            // Soft Peach
                    "Pending" => new SolidColorBrush(Color.Parse("#E0D0E0")),         // Light Mauve Gray
                    _ => new SolidColorBrush(Color.Parse("#E0D0E0"))                  // Light Mauve Gray
                };
            }
            return new SolidColorBrush(Color.Parse("#E0D0E0"));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts Priority enum to display text
    /// </summary>
    public class PriorityToTextConverter : IValueConverter
    {
        public static readonly PriorityToTextConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Priority priority)
            {
                return priority switch
                {
                    Priority.Low => "Low",
                    Priority.Medium => "Medium",
                    Priority.High => "High",
                    Priority.Urgent => "Urgent",
                    _ => "Medium"
                };
            }
            return "Medium";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts Category string to appropriate background color using Mauve Macaron palette
    /// </summary>
    public class CategoryToColorConverter : IValueConverter
    {
        public static readonly CategoryToColorConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string category)
            {
                return category.ToLower() switch
                {
                    "work" => new SolidColorBrush(Color.Parse("#B8D4F0")),           // Soft Blue
                    "personal" => new SolidColorBrush(Color.Parse("#F5D5B8")),        // Soft Peach
                    "health" => new SolidColorBrush(Color.Parse("#C8E6C8")),          // Soft Green
                    "finance" => new SolidColorBrush(Color.Parse("#F5E6A3")),         // Soft Yellow
                    "social" => new SolidColorBrush(Color.Parse("#D4C5F9")),          // Soft Lavender
                    "education" => new SolidColorBrush(Color.Parse("#D4C5F9")),       // Soft Lavender
                    "other" => new SolidColorBrush(Color.Parse("#F0F0F0")),          // Light Gray
                    _ => new SolidColorBrush(Color.Parse("#B8D4F0"))                  // Default to Soft Blue
                };
            }
            return new SolidColorBrush(Color.Parse("#B8D4F0"));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts Category string to display text with emojis
    /// </summary>
    public class CategoryToTextConverter : IValueConverter
    {
        public static readonly CategoryToTextConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string category)
            {
                return category.ToLower() switch
                {
                    "work" => "💼 Work",
                    "personal" => "👤 Personal",
                    "health" => "🏥 Health",
                    "finance" => "💰 Finance",
                    "social" => "👥 Social",
                    "education" => "📚 Education",
                    "other" => "📌 Other",
                    _ => $"📌 {category}"
                };
            }
            return "📌 Other";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts RecurrenceType to interval text for UI display
    /// </summary>
    public class RecurrenceIntervalTextConverter : IValueConverter
    {
        public static readonly RecurrenceIntervalTextConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is RecurrenceType recurrenceType)
            {
                return recurrenceType switch
                {
                    RecurrenceType.Daily => "day(s)",
                    RecurrenceType.Weekly => "week(s)",
                    RecurrenceType.BiWeekly => "bi-week(s)",
                    RecurrenceType.Monthly => "month(s)",
                    RecurrenceType.Custom => "day(s)",
                    _ => "day(s)"
                };
            }
            return "day(s)";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts DurationType to text for UI display
    /// </summary>
    public class DurationTypeToTextConverter : IValueConverter
    {
        public static readonly DurationTypeToTextConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is DurationType durationType)
            {
                return durationType switch
                {
                    DurationType.Days => "day(s)",
                    DurationType.Months => "month(s)",
                    DurationType.Occurrences => "occurrence(s)",
                    _ => "day(s)"
                };
            }
            return "day(s)";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts DurationType to visibility for duration value input
    /// </summary>
    public class DurationTypeToVisibilityConverter : IValueConverter
    {
        public static readonly DurationTypeToVisibilityConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is DurationType durationType)
            {
                return durationType switch
                {
                    DurationType.Days => true,
                    DurationType.Months => true,
                    DurationType.Occurrences => true,
                    _ => false
                };
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts DurationType to visibility for end date picker
    /// </summary>
    public class EndDateVisibilityConverter : IValueConverter
    {
        public static readonly EndDateVisibilityConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is DurationType durationType)
            {
                return durationType == DurationType.EndDate;
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts DurationType to visibility for no end date text
    /// </summary>
    public class NoEndVisibilityConverter : IValueConverter
    {
        public static readonly NoEndVisibilityConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is DurationType durationType)
            {
                return durationType == DurationType.NoEnd;
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
