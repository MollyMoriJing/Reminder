using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using ReminderApp.Models;

namespace ReminderApp.Data
{
    /// <summary>
    /// Entity Framework database context for the reminder application
    /// </summary>
    public class ReminderDbContext : DbContext
    {
        /// <summary>
        /// Database path for SQLite storage
        /// </summary>
        private static readonly string DbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ReminderApp",
            "reminders.db");

        /// <summary>
        /// DbSet for reminders
        /// </summary>
        public DbSet<Reminder> Reminders { get; set; }

        /// <summary>
        /// Configures the database connection and options
        /// </summary>
        /// <param name="optionsBuilder">The options builder to configure</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Ensure the directory exists
            var directory = Path.GetDirectoryName(DbPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }

        /// <summary>
        /// Configures the model and relationships
        /// </summary>
        /// <param name="modelBuilder">The model builder to configure</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Reminder>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.ReminderDateTime).IsRequired();
                entity.Property(e => e.Priority).IsRequired();
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
                entity.Property(e => e.IsCompleted).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.ModifiedAt).IsRequired();
                
                // Recurring properties
                entity.Property(e => e.IsRecurring).IsRequired();
                entity.Property(e => e.RecurrenceType).IsRequired();
                entity.Property(e => e.RecurrenceInterval).IsRequired();
                entity.Property(e => e.RecurringGroupId);
                entity.Property(e => e.RecurrenceEndDate);
                entity.Property(e => e.MaxOccurrences);
                entity.Property(e => e.IsOriginalRecurring).IsRequired();
                entity.Property(e => e.OccurrenceNumber).IsRequired();

                // Indexes
                entity.HasIndex(e => e.ReminderDateTime);
                entity.HasIndex(e => e.Priority);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.IsCompleted);
                entity.HasIndex(e => e.CreatedAt);
                
                // Recurring indexes
                entity.HasIndex(e => e.IsRecurring);
                entity.HasIndex(e => e.RecurringGroupId);
                entity.HasIndex(e => e.RecurrenceEndDate);
            });
        }

        /// <summary>
        /// Ensures the database is created and up to date
        /// </summary>
        public void EnsureDatabaseCreated()
        {
            Database.EnsureCreated();
        }
    }
}
