using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using ReminderApp.Models;

namespace ReminderApp.Utils
{
    /// <summary>
    /// Converts a reminder to border color based on selection state
    /// </summary>
    public class SelectionToBorderConverter : IValueConverter
    {
        public static readonly SelectionToBorderConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Reminder selectedReminder && parameter is Reminder currentReminder)
            {
                // If this reminder is the selected one, return selected border color
                if (selectedReminder.Id == currentReminder.Id)
                {
                    return new SolidColorBrush(Color.Parse("#0078D4"));
                }
            }
            
            // Default border color for unselected items
            return new SolidColorBrush(Color.Parse("#E0E0E0"));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}


