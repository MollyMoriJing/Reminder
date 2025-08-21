using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using ReminderApp.Models;

namespace ReminderApp.Utils
{
    /// <summary>
    /// Converts a reminder to background color based on selection state
    /// </summary>
    public class SelectionToBackgroundConverter : IValueConverter
    {
        public static readonly SelectionToBackgroundConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Reminder selectedReminder && parameter is Reminder currentReminder)
            {
                // If this reminder is the selected one, return selected background
                if (selectedReminder.Id == currentReminder.Id)
                {
                    return new SolidColorBrush(Color.Parse("#E3F2FD"));
                }
            }
            
            // Default background for unselected items
            return new SolidColorBrush(Color.Parse("#F8F9FA"));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}


