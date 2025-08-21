using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia;
using ReminderApp.Models;

namespace ReminderApp.Utils
{
    /// <summary>
    /// Converts a reminder to border thickness based on selection state
    /// </summary>
    public class SelectionToBorderThicknessConverter : IValueConverter
    {
        public static readonly SelectionToBorderThicknessConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Reminder selectedReminder && parameter is Reminder currentReminder)
            {
                // If this reminder is the selected one, return selected border thickness
                if (selectedReminder.Id == currentReminder.Id)
                {
                    return new Thickness(2);
                }
            }
            
            // Default border thickness for unselected items
            return new Thickness(1);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
