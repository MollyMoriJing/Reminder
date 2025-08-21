using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReminderApp.Data;
using ReminderApp.Models;

namespace ReminderApp.Services
{
    /// <summary>
    /// Implementation of the reminder service using Entity Framework
    /// </summary>
    public class ReminderService : IReminderService
    {
        private readonly ReminderDbContext _context;

        /// <summary>
        /// Initializes a new instance of the ReminderService
        /// </summary>
        /// <param name="context">The database context</param>
        public ReminderService(ReminderDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new reminder
        /// </summary>
        /// <param name="reminder">The reminder to add</param>
        /// <returns>The added reminder with generated ID</returns>
        public async Task<Reminder> AddReminderAsync(Reminder reminder)
        {
            try
            {
                Console.WriteLine($"AddReminderAsync: Adding reminder '{reminder.Title}'");
                Console.WriteLine($"  - IsRecurring: {reminder.IsRecurring}");
                Console.WriteLine($"  - RecurrenceType: {reminder.RecurrenceType}");
                Console.WriteLine($"  - RecurrenceInterval: {reminder.RecurrenceInterval}");
                Console.WriteLine($"  - DurationType: Not available in current database schema");
                Console.WriteLine($"  - RecurrenceEndDate: {reminder.RecurrenceEndDate}");
                Console.WriteLine($"  - MaxOccurrences: {reminder.MaxOccurrences}");

                if (reminder.IsRecurring && reminder.RecurrenceType != RecurrenceType.None)
                {
                    Console.WriteLine("AddReminderAsync: Creating recurring reminder...");
                    // Use EndDate mode based on the computed RecurrenceEndDate
                    return await CreateRecurringReminderAsync(reminder, reminder.RecurrenceType,
                        reminder.RecurrenceInterval, DurationType.EndDate, null, reminder.RecurrenceEndDate);
                }
                else
                {
                    Console.WriteLine("AddReminderAsync: Creating single reminder...");
                    reminder.CreatedAt = DateTime.Now;
                    reminder.ModifiedAt = DateTime.Now;
                    
                    _context.Reminders.Add(reminder);
                    await _context.SaveChangesAsync();
                    
                    return reminder;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AddReminderAsync ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        /// <summary>
        /// Updates an existing reminder
        /// </summary>
        /// <summary>
        /// Updates an existing reminder
        /// </summary>
        /// <param name="reminder">The reminder to update</param>
        /// <returns>The updated reminder</returns>
        public async Task<Reminder> UpdateReminderAsync(Reminder reminder)
        {
            try
            {
                Console.WriteLine($"UpdateReminderAsync: Starting update for reminder ID {reminder.Id}");
                Console.WriteLine($"  - Title: {reminder.Title}");
                Console.WriteLine($"  - DateTime: {reminder.ReminderDateTime}");
                Console.WriteLine($"  - Completed: {reminder.IsCompleted}");
                
                reminder.ModifiedAt = DateTime.Now;
                
                _context.Reminders.Update(reminder);
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"UpdateReminderAsync: SaveChangesAsync returned {result} rows affected");
                
                // Verify the reminder still exists after update
                var updatedReminder = await _context.Reminders.FindAsync(reminder.Id);
                if (updatedReminder != null)
                {
                    Console.WriteLine($"UpdateReminderAsync: Reminder {reminder.Id} still exists after update");
                }
                else
                {
                    Console.WriteLine($"UpdateReminderAsync: ERROR - Reminder {reminder.Id} disappeared after update!");
                }
                
                return reminder;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateReminderAsync ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        /// <summary>
        /// Deletes a reminder by ID
        /// </summary>
        /// <param name="id">The ID of the reminder to delete</param>
        /// <param name="deleteEntireSeries">Whether to delete the entire recurring series</param>
        /// <returns>True if deletion was successful</returns>
        public async Task<bool> DeleteReminderAsync(int id, bool deleteEntireSeries = false)
        {
            var reminder = await _context.Reminders.FindAsync(id);
            if (reminder == null)
                return false;

            try
            {
                Console.WriteLine($"DeleteReminderAsync: Deleting reminder '{reminder.Title}' (ID: {id})");
                Console.WriteLine($"  - IsRecurring: {reminder.IsRecurring}");
                Console.WriteLine($"  - RecurringGroupId: {reminder.RecurringGroupId}");
                Console.WriteLine($"  - DeleteEntireSeries: {deleteEntireSeries}");

                if (reminder.IsRecurring && reminder.RecurringGroupId.HasValue && deleteEntireSeries)
                {
                    Console.WriteLine("DeleteReminderAsync: Deleting entire recurring series...");
                    
                    // Delete all reminders in the same recurring group
                    var remindersToDelete = await _context.Reminders
                        .Where(r => r.RecurringGroupId == reminder.RecurringGroupId)
                        .ToListAsync();
                    
                    Console.WriteLine($"DeleteReminderAsync: Found {remindersToDelete.Count} reminders in series to delete");
                    
                    _context.Reminders.RemoveRange(remindersToDelete);
                    var result = await _context.SaveChangesAsync();
                    
                    Console.WriteLine($"DeleteReminderAsync: Successfully deleted {result} reminders from series");
                    return result > 0;
                }
                else
                {
                    Console.WriteLine("DeleteReminderAsync: Deleting single reminder...");
                    _context.Reminders.Remove(reminder);
                    var result = await _context.SaveChangesAsync();
                    
                    Console.WriteLine($"DeleteReminderAsync: Successfully deleted single reminder");
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteReminderAsync ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Gets a reminder by ID
        /// </summary>
        /// <param name="id">The ID of the reminder to retrieve</param>
        /// <returns>The reminder if found, null otherwise</returns>
        public async Task<Reminder?> GetReminderByIdAsync(int id)
        {
            return await _context.Reminders.FindAsync(id);
        }

        /// <summary>
        /// Gets all reminders
        /// </summary>
        /// <returns>List of all reminders</returns>
        public async Task<List<Reminder>> GetAllRemindersAsync()
        {
            try
            {
                Console.WriteLine($"GetAllRemindersAsync: Starting database query");
                var reminders = await _context.Reminders
                    .OrderBy(r => r.ReminderDateTime)
                    .ToListAsync();
                Console.WriteLine($"GetAllRemindersAsync: Found {reminders.Count} reminders in database");
                
                // Debug: Log each reminder
                foreach (var reminder in reminders)
                {
                    Console.WriteLine($"  - ID: {reminder.Id}, Title: {reminder.Title}, DateTime: {reminder.ReminderDateTime}, Completed: {reminder.IsCompleted}");
                }
                
                return reminders;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAllRemindersAsync ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return new List<Reminder>();
            }
        }

        /// <summary>
        /// Gets reminders due today
        /// </summary>
        /// <returns>List of reminders due today</returns>
        public async Task<List<Reminder>> GetTodayRemindersAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            
            return await _context.Reminders
                .Where(r => r.ReminderDateTime >= today && r.ReminderDateTime < tomorrow)
                .OrderBy(r => r.ReminderDateTime)
                .ToListAsync();
        }

        /// <summary>
        /// Gets upcoming reminders (not completed, future dates)
        /// </summary>
        /// <returns>List of upcoming reminders</returns>
        public async Task<List<Reminder>> GetUpcomingRemindersAsync()
        {
            return await _context.Reminders
                .Where(r => !r.IsCompleted && r.ReminderDateTime > DateTime.Now)
                .OrderBy(r => r.ReminderDateTime)
                .ToListAsync();
        }

        /// <summary>
        /// Gets overdue reminders
        /// </summary>
        /// <returns>List of overdue reminders</returns>
        public async Task<List<Reminder>> GetOverdueRemindersAsync()
        {
            return await _context.Reminders
                .Where(r => !r.IsCompleted && r.ReminderDateTime < DateTime.Now)
                .OrderBy(r => r.ReminderDateTime)
                .ToListAsync();
        }

        /// <summary>
        /// Gets reminders by priority
        /// </summary>
        /// <param name="priority">The priority level to filter by</param>
        /// <returns>List of reminders with the specified priority</returns>
        public async Task<List<Reminder>> GetRemindersByPriorityAsync(Priority priority)
        {
            return await _context.Reminders
                .Where(r => r.Priority == priority)
                .OrderBy(r => r.ReminderDateTime)
                .ToListAsync();
        }

        /// <summary>
        /// Gets reminders by category
        /// </summary>
        /// <param name="category">The category to filter by</param>
        /// <returns>List of reminders in the specified category</returns>
        public async Task<List<Reminder>> GetRemindersByCategoryAsync(string category)
        {
            return await _context.Reminders
                .Where(r => r.Category == category)
                .OrderBy(r => r.ReminderDateTime)
                .ToListAsync();
        }

        /// <summary>
        /// Marks a reminder as completed
        /// </summary>
        /// <param name="id">The ID of the reminder to mark as completed</param>
        /// <returns>True if operation was successful</returns>
        public async Task<bool> MarkAsCompletedAsync(int id)
        {
            var reminder = await _context.Reminders.FindAsync(id);
            if (reminder == null)
                return false;

            reminder.IsCompleted = true;
            reminder.ModifiedAt = DateTime.Now;
            
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Undoes completion and marks a reminder as pending
        /// </summary>
        /// <param name="id">The ID of the reminder to undo completion</param>
        /// <returns>True if operation was successful</returns>
                public async Task<bool> UndoCompletedAsync(int id)
        {
            try
            {
                Console.WriteLine($"UndoCompletedAsync: Starting undo for reminder ID {id}");
                
                var reminder = await _context.Reminders.FindAsync(id);
                if (reminder == null)
                {
                    Console.WriteLine($"UndoCompletedAsync: ERROR - Reminder {id} not found in database");
                    return false;
                }

                Console.WriteLine($"UndoCompletedAsync: Found reminder '{reminder.Title}', currently completed: {reminder.IsCompleted}");
                
                reminder.IsCompleted = false;
                reminder.ModifiedAt = DateTime.Now;

                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"UndoCompletedAsync: SaveChangesAsync returned {result} rows affected");
                
                // Verify the change was saved
                var updatedReminder = await _context.Reminders.FindAsync(id);
                if (updatedReminder != null && !updatedReminder.IsCompleted)
                {
                    Console.WriteLine($"UndoCompletedAsync: SUCCESS - Reminder {id} is now marked as not completed");
                    return true;
                }
                else
                {
                    Console.WriteLine($"UndoCompletedAsync: ERROR - Reminder {id} still shows as completed after undo");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UndoCompletedAsync ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Searches reminders by text
        /// </summary>
        /// <param name="searchTerm">The text to search for</param>
        /// <returns>List of matching reminders</returns>
        public async Task<List<Reminder>> SearchRemindersAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllRemindersAsync();

            var term = searchTerm.ToLower();
            return await _context.Reminders
                .Where(r => r.Title.ToLower().Contains(term) || 
                           r.Description.ToLower().Contains(term) ||
                           r.Category.ToLower().Contains(term))
                .OrderBy(r => r.ReminderDateTime)
                .ToListAsync();
        }

        /// <summary>
        /// Creates a recurring reminder with all future instances
        /// </summary>
        /// <param name="reminder">The base reminder to create recurring instances for</param>
        /// <param name="recurrenceType">Type of recurrence</param>
        /// <param name="recurrenceInterval">Interval for recurrence</param>
        /// <param name="durationType">How long the recurrence should last</param>
        /// <param name="durationValue">Value for duration (days, months, or occurrences)</param>
        /// <param name="endDate">Specific end date if applicable</param>
        /// <returns>The created recurring reminder group</returns>
        public async Task<Reminder> CreateRecurringReminderAsync(Reminder reminder, RecurrenceType recurrenceType, 
            int recurrenceInterval, DurationType durationType, int? durationValue, DateTime? endDate)
        {
            try
            {
                Console.WriteLine($"CreateRecurringReminderAsync: Creating recurring reminder '{reminder.Title}'");
                Console.WriteLine($"  RecurrenceType: {recurrenceType}, Interval: {recurrenceInterval}");
                Console.WriteLine($"  DurationType: {durationType}, DurationValue: {durationValue}, EndDate: {endDate}");

                // Set recurring properties on the base reminder
                reminder.IsRecurring = true;
                reminder.RecurrenceType = recurrenceType;
                reminder.RecurrenceInterval = recurrenceInterval;
                reminder.IsOriginalRecurring = true;
                reminder.OccurrenceNumber = 1;
                reminder.CreatedAt = DateTime.Now;
                reminder.ModifiedAt = DateTime.Now;

                // Calculate end date based on duration type
                DateTime calculatedEndDate = CalculateEndDate(reminder.ReminderDateTime, durationType, durationValue, endDate);
                reminder.RecurrenceEndDate = calculatedEndDate;

                // Calculate max occurrences
                reminder.MaxOccurrences = CalculateMaxOccurrences(reminder.ReminderDateTime, calculatedEndDate, recurrenceType, recurrenceInterval);

                Console.WriteLine($"  Calculated end date: {calculatedEndDate}");
                Console.WriteLine($"  Max occurrences: {reminder.MaxOccurrences}");

                // Use a transaction to ensure all operations succeed or fail together
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Save the original reminder first
                    _context.Reminders.Add(reminder);
                    await _context.SaveChangesAsync();

                    // Generate a unique group ID (use the original reminder's ID)
                    var recurringGroupId = reminder.Id;
                    reminder.RecurringGroupId = recurringGroupId;

                    // Generate all future instances
                    var instances = GenerateRecurringInstances(reminder, recurringGroupId);
                    Console.WriteLine($"  Generated {instances.Count} recurring instances");

                    // Add all instances to the database
                    foreach (var instance in instances)
                    {
                        _context.Reminders.Add(instance);
                    }

                    await _context.SaveChangesAsync();

                    // Commit the transaction
                    await transaction.CommitAsync();

                    Console.WriteLine($"CreateRecurringReminderAsync: Successfully created recurring reminder group with {instances.Count + 1} total reminders");
                    return reminder;
                }
                catch (Exception ex)
                {
                    // Rollback the transaction on error
                    await transaction.RollbackAsync();
                    Console.WriteLine($"CreateRecurringReminderAsync: Transaction failed, rolling back. Error: {ex.Message}");
                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateRecurringReminderAsync ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        /// <summary>
        /// Gets all reminders in a recurring group
        /// </summary>
        /// <param name="recurringGroupId">The recurring group ID</param>
        /// <returns>List of reminders in the group</returns>
        public async Task<List<Reminder>> GetRecurringGroupAsync(int recurringGroupId)
        {
            return await _context.Reminders
                .Where(r => r.RecurringGroupId == recurringGroupId)
                .OrderBy(r => r.ReminderDateTime)
                .ToListAsync();
        }

        /// <summary>
        /// Deletes a single instance of a recurring reminder
        /// </summary>
        /// <param name="id">The reminder ID to delete</param>
        /// <returns>True if successful</returns>
        public async Task<bool> DeleteRecurringInstanceAsync(int id)
        {
            var reminder = await _context.Reminders.FindAsync(id);
            if (reminder == null) return false;

            _context.Reminders.Remove(reminder);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Deletes an entire recurring group
        /// </summary>
        /// <param name="recurringGroupId">The recurring group ID to delete</param>
        /// <returns>True if successful</returns>
        public async Task<bool> DeleteRecurringGroupAsync(int recurringGroupId)
        {
            var reminders = await _context.Reminders
                .Where(r => r.RecurringGroupId == recurringGroupId)
                .ToListAsync();

            if (!reminders.Any()) return false;

            _context.Reminders.RemoveRange(reminders);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Updates all reminders in a recurring group
        /// </summary>
        public async Task<bool> UpdateRecurringGroupAsync(int recurringGroupId, Reminder template)
        {
            try
            {
                var groupReminders = await GetRecurringGroupAsync(recurringGroupId);
                if (!groupReminders.Any()) return false;

                foreach (var reminder in groupReminders)
                {
                    reminder.Title = template.Title;
                    reminder.Description = template.Description;
                    reminder.Priority = template.Priority;
                    reminder.Category = template.Category;
                    reminder.ModifiedAt = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating recurring group: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Converts a single reminder to recurring
        /// </summary>
        public async Task<bool> ConvertToRecurringAsync(Reminder reminder, RecurrenceType recurrenceType, int recurrenceInterval)
        {
            try
            {
                reminder.IsRecurring = true;
                reminder.RecurrenceType = recurrenceType;
                reminder.RecurrenceInterval = recurrenceInterval;
                reminder.IsOriginalRecurring = true;
                reminder.OccurrenceNumber = 1;
                reminder.ModifiedAt = DateTime.Now;

                // Generate recurring instances
                var instances = GenerateRecurringInstances(reminder, reminder.Id);
                foreach (var instance in instances)
                {
                    _context.Reminders.Add(instance);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting to recurring: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Removes a reminder from its recurring group
        /// </summary>
        public async Task<bool> RemoveFromRecurringGroupAsync(int reminderId)
        {
            try
            {
                var reminder = await _context.Reminders.FindAsync(reminderId);
                if (reminder == null) return false;

                reminder.IsRecurring = false;
                reminder.RecurringGroupId = null;
                reminder.RecurrenceType = RecurrenceType.None;
                reminder.RecurrenceInterval = 1;
                reminder.IsOriginalRecurring = false;
                reminder.OccurrenceNumber = 1;
                reminder.ModifiedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing from recurring group: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Calculates the end date for a recurring reminder
        /// </summary>
        private DateTime CalculateEndDate(DateTime startDate, DurationType durationType, int? durationValue, DateTime? endDate)
        {
            if (durationType == DurationType.EndDate && endDate.HasValue)
                return endDate.Value;

            if (durationType == DurationType.NoEnd)
                return startDate.AddYears(100); // Far future

            // Handle specific duration types
            if (durationType == DurationType.FifteenDays)
                return startDate.AddDays(15);
            if (durationType == DurationType.OneMonth)
                return startDate.AddMonths(1);
            if (durationType == DurationType.TwoMonths)
                return startDate.AddMonths(2);
            if (durationType == DurationType.ThreeMonths)
                return startDate.AddMonths(3);
            if (durationType == DurationType.SixMonths)
                return startDate.AddMonths(6);
            if (durationType == DurationType.OneYear)
                return startDate.AddYears(1);

            // Handle generic duration types
            if (!durationValue.HasValue)
                return startDate.AddDays(30); // Default to 30 days

            return durationType switch
            {
                DurationType.Days => startDate.AddDays(durationValue.Value),
                DurationType.Months => startDate.AddMonths(durationValue.Value),
                DurationType.Occurrences => startDate.AddDays(durationValue.Value * 30), // Rough estimate
                _ => startDate.AddDays(30)
            };
        }

        /// <summary>
        /// Calculates the maximum number of occurrences for a recurring reminder
        /// </summary>
        private int CalculateMaxOccurrences(DateTime startDate, DateTime endDate, RecurrenceType recurrenceType, int interval)
        {
            if (endDate <= startDate) return 1;

            var totalDays = (endDate - startDate).Days;
            var totalMonths = ((endDate.Year - startDate.Year) * 12) + endDate.Month - startDate.Month;

            return recurrenceType switch
            {
                RecurrenceType.Daily => Math.Max(1, totalDays / interval),
                RecurrenceType.Weekly => Math.Max(1, totalDays / (interval * 7)),
                RecurrenceType.BiWeekly => Math.Max(1, totalDays / (interval * 14)),
                RecurrenceType.Monthly => Math.Max(1, totalMonths / interval),
                RecurrenceType.Yearly => Math.Max(1, (endDate.Year - startDate.Year) / interval),
                RecurrenceType.Custom => Math.Max(1, totalDays / interval),
                _ => 1
            };
        }

        /// <summary>
        /// Generates all recurring instances for a reminder
        /// </summary>
        private List<Reminder> GenerateRecurringInstances(Reminder originalReminder, int recurringGroupId)
        {
            var instances = new List<Reminder>();
            var currentDate = originalReminder.ReminderDateTime;
            var occurrenceNumber = 2; // Start from 2 since original is 1

            while (currentDate < originalReminder.RecurrenceEndDate && 
                   occurrenceNumber <= originalReminder.MaxOccurrences)
            {
                var nextDate = CalculateNextOccurrence(currentDate, originalReminder.RecurrenceType, originalReminder.RecurrenceInterval);
                if (nextDate <= currentDate) break; // Prevent infinite loops

                var instance = new Reminder
                {
                    Title = originalReminder.Title,
                    Description = originalReminder.Description,
                    ReminderDateTime = nextDate,
                    Priority = originalReminder.Priority,
                    Category = originalReminder.Category,
                    IsRecurring = true,
                    RecurringGroupId = recurringGroupId,
                    RecurrenceType = originalReminder.RecurrenceType,
                    RecurrenceInterval = originalReminder.RecurrenceInterval,
                    RecurrenceEndDate = originalReminder.RecurrenceEndDate,
                    MaxOccurrences = originalReminder.MaxOccurrences,
                    IsOriginalRecurring = false,
                    OccurrenceNumber = occurrenceNumber,
                    IsCompleted = false,
                    CreatedAt = DateTime.Now,
                    ModifiedAt = DateTime.Now
                };

                instances.Add(instance);
                currentDate = nextDate;
                occurrenceNumber++;
            }

            return instances;
        }

        /// <summary>
        /// Calculates the next occurrence date for a recurring reminder
        /// </summary>
        private DateTime CalculateNextOccurrence(DateTime currentDate, RecurrenceType recurrenceType, int interval)
        {
            return recurrenceType switch
            {
                RecurrenceType.Daily => currentDate.AddDays(interval),
                RecurrenceType.Weekly => currentDate.AddDays(interval * 7),
                RecurrenceType.BiWeekly => currentDate.AddDays(interval * 14),
                RecurrenceType.Monthly => currentDate.AddMonths(interval),
                RecurrenceType.Yearly => currentDate.AddYears(interval),
                RecurrenceType.Custom => currentDate.AddDays(interval),
                _ => currentDate.AddDays(1)
            };
        }
    }
}
