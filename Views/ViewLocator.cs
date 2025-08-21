using Avalonia.Controls;
using Avalonia.Controls.Templates;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ReminderApp.Views
{
    /// <summary>
    /// View locator for mapping ViewModels to Views in Avalonia
    /// </summary>
    public class ViewLocator : IDataTemplate
    {
        private readonly Dictionary<Type, Type> _viewModelToViewMap = new()
        {
            { typeof(ReminderApp.ViewModels.MainWindowViewModel), typeof(ReminderApp.Views.MainWindow) },
            { typeof(ReminderApp.ViewModels.AddReminderViewModel), typeof(ReminderApp.Views.AddReminderWindow) },
            { typeof(ReminderApp.ViewModels.EditReminderViewModel), typeof(ReminderApp.Views.EditReminderWindow) }
        };

        /// <summary>
        /// Builds the view for the given data
        /// </summary>
        /// <param name="data">The data context</param>
        /// <returns>The built control</returns>
        public Control Build(object? data)
        {
            if (data == null)
                return new TextBlock { Text = "No data" };

            var viewModelType = data.GetType();
            
            if (_viewModelToViewMap.TryGetValue(viewModelType, out var viewType))
            {
                return (Control)Activator.CreateInstance(viewType)!;
            }

            // Fallback: try to find view by naming convention
            var viewName = viewModelType.Name.Replace("ViewModel", "View");
            var fallbackViewType = Type.GetType($"ReminderApp.Views.{viewName}");
            
            if (fallbackViewType != null)
            {
                return (Control)Activator.CreateInstance(fallbackViewType)!;
            }

            return new TextBlock { Text = $"No view found for {viewModelType.Name}" };
        }

        /// <summary>
        /// Checks if the data template can build a view for the given data
        /// </summary>
        /// <param name="data">The data to check</param>
        /// <returns>True if the template can build a view</returns>
        public bool Match(object? data)
        {
            if (data == null)
                return false;

            var viewModelType = data.GetType();
            return _viewModelToViewMap.ContainsKey(viewModelType) || 
                   viewModelType.Name.EndsWith("ViewModel");
        }
    }
}
