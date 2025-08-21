using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ReminderApp.Models;

namespace ReminderApp.Services
{
    /// <summary>
    /// Interface for reminder management operations
    /// </summary>
    public interface IReminderService
    {
        /// <summary>
        /// Adds a new reminder
        /// </summary>
        /// <param name="reminder">The reminder to add</param>
        /// <returns>The added reminder with generated ID</returns>
        Task<Reminder> AddReminderAsync(Reminder reminder);

        /// <summary>
        /// Updates an existing reminder
        /// </summary>
        /// <param name="reminder">The reminder to update</param>
        /// <returns>The updated reminder</returns>
        Task<Reminder> UpdateReminderAsync(Reminder reminder);

        /// <summary>
        /// Deletes a reminder by ID
        /// </summary>
        /// <param name="id">The ID of the reminder to delete</param>
        /// <param name="deleteEntireSeries">Whether to delete the entire recurring series</param>
        /// <returns>True if deletion was successful</returns>
        Task<bool> DeleteReminderAsync(int id, bool deleteEntireSeries = false);

        /// <summary>
        /// Gets a reminder by ID
        /// </summary>
        /// <param name="id">The ID of the reminder to retrieve</param>
        /// <returns>The reminder if found, null otherwise</returns>
        Task<Reminder?> GetReminderByIdAsync(int id);

        /// <summary>
        /// Gets all reminders
        /// </summary>
        /// <returns>List of all reminders</returns>
        Task<List<Reminder>> GetAllRemindersAsync();

        /// <summary>
        /// Gets reminders due today
        /// </summary>
        /// <returns>List of reminders due today</returns>
        Task<List<Reminder>> GetTodayRemindersAsync();

        /// <summary>
        /// Gets upcoming reminders (not completed, future dates)
        /// </summary>
        /// <returns>List of upcoming reminders</returns>
        Task<List<Reminder>> GetUpcomingRemindersAsync();

        /// <summary>
        /// Gets overdue reminders
        /// </summary>
        /// <returns>List of overdue reminders</returns>
        Task<List<Reminder>> GetOverdueRemindersAsync();

        /// <summary>
        /// Gets reminders by priority
        /// </summary>
        /// <param name="priority">The priority level to filter by</param>
        /// <returns>List of reminders with the specified priority</returns>
        Task<List<Reminder>> GetRemindersByPriorityAsync(Priority priority);

        /// <summary>
        /// Gets reminders by category
        /// </summary>
        /// <param name="category">The category to filter by</param>
        /// <returns>List of reminders in the specified category</returns>
        Task<List<Reminder>> GetRemindersByCategoryAsync(string category);

        /// <summary>
        /// Marks a reminder as completed
        /// </summary>
        /// <param name="id">The ID of the reminder to mark as completed</param>
        /// <returns>True if operation was successful</returns>
        Task<bool> MarkAsCompletedAsync(int id);

        /// <summary>
        /// Undoes the completion of a reminder
        /// </summary>
        Task<bool> UndoCompletedAsync(int id);

        /// <summary>
        /// Creates a recurring reminder with all future instances
        /// </summary>
        Task<Reminder> CreateRecurringReminderAsync(Reminder reminder, RecurrenceType recurrenceType, int recurrenceInterval, DurationType durationType, int? durationValue, DateTime? endDate);

        /// <summary>
        /// Gets all reminders in a recurring group
        /// </summary>
        Task<List<Reminder>> GetRecurringGroupAsync(int recurringGroupId);

        /// <summary>
        /// Deletes a single instance of a recurring reminder
        /// </summary>
        Task<bool> DeleteRecurringInstanceAsync(int id);

        /// <summary>
        /// Deletes an entire recurring group
        /// </summary>
        Task<bool> DeleteRecurringGroupAsync(int recurringGroupId);

        /// <summary>
        /// Updates all reminders in a recurring group
        /// </summary>
        Task<bool> UpdateRecurringGroupAsync(int recurringGroupId, Reminder template);

        /// <summary>
        /// Converts a single reminder to recurring
        /// </summary>
        Task<bool> ConvertToRecurringAsync(Reminder reminder, RecurrenceType recurrenceType, int recurrenceInterval);

        /// <summary>
        /// Removes a reminder from its recurring group
        /// </summary>
        Task<bool> RemoveFromRecurringGroupAsync(int reminderId);

        /// <summary>
        /// Searches reminders by text
        /// </summary>
        /// <param name="searchTerm">The text to search for</param>
        /// <returns>List of matching reminders</returns>
        Task<List<Reminder>> SearchRemindersAsync(string searchTerm);
    }
}
