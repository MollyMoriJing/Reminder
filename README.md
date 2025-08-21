# A Simple Reminder!

A cross-platform desktop reminder application built with C# .NET and Avalonia UI, designed to run on macOS, Windows, and Linux.

## Features

### Core Functionality

- ✅ **Add Reminders Manually** - Create reminders with title, description, date/time, priority, and category
- ✅ **Daily Reminder Management** - View, edit, delete, and mark reminders as completed
- ✅ **Notification System** - macOS native notifications with sound alerts
- ✅ **Data Storage** - SQLite database with persistent storage between sessions
- ✅ **Background Processing** - Automatic reminder checking every minute

### User Interface

- 🎨 **Modern Design** - Clean, intuitive interface following modern UI principles
- 📱 **Responsive Layout** - Adapts to different window sizes
- 🔍 **Search & Filter** - Find reminders by text, category, priority, and completion status
- 📅 **Multiple Views** - Today's reminders, upcoming reminders, and full list
- ⌨️ **Keyboard Shortcuts** - Efficient navigation and operation

### Advanced Features

- 🔄 **Recurring Reminders** - Daily, weekly, monthly, and yearly patterns
- ⏰ **Snooze Functionality** - Postpone reminders for later
- 🏷️ **Categories & Tags** - Organize reminders by type
- 📊 **Priority Levels** - Low, Medium, High, and Urgent priorities
- 🎵 **Sound Notifications** - macOS-compatible system sounds

## System Requirements

- **Operating System**: macOS 10.15+, Windows 10+, or Linux (Ubuntu 18.04+)
- **Runtime**: .NET 8.0 Runtime
- **Memory**: 100MB RAM minimum
- **Storage**: 50MB disk space

## Installation

### Prerequisites

1. **Install .NET 8.0 SDK**

   - Download from [Microsoft .NET Downloads](https://dotnet.microsoft.com/download)
   - Verify installation: `dotnet --version`

2. **For macOS Development** (optional)
   - Install Xcode Command Line Tools: `xcode-select --install`
   - Install Visual Studio for Mac or use VS Code with C# extension

### Building from Source

1. **Clone the Repository**

   ```bash
   git clone <repository-url>
   cd ReminderApp
   ```

2. **Restore Dependencies**

   ```bash
   dotnet restore
   ```

3. **Build the Application**

   ```bash
   dotnet build
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

### Creating a Release Build

1. **Publish for macOS**

   ```bash
   dotnet publish -c Release -r osx-x64 --self-contained true
   ```

2. **Publish for Windows**

   ```bash
   dotnet publish -c Release -r win-x64 --self-contained true
   ```

3. **Publish for Linux**
   ```bash
   dotnet publish -c Release -r linux-x64 --self-contained true
   ```

## Usage

### Getting Started

1. **Launch the Application**

   - Double-click the executable or run from terminal
   - The app will create its database in the user's Application Data folder

2. **Add Your First Reminder**

   - Click "Add Reminder" button
   - Fill in the title, description, date/time, and priority
   - Choose a category or create a new one
   - Click "Save Reminder"

3. **Manage Reminders**
   - View all reminders in the main list
   - Use search and filters to find specific reminders
   - Edit, delete, or mark reminders as completed
   - Snooze reminders that need attention later

### Keyboard Shortcuts

- **Cmd+N** (macOS) / **Ctrl+N** (Windows/Linux) - Add new reminder
- **Cmd+E** (macOS) / **Ctrl+E** (Windows/Linux) - Edit selected reminder
- **Delete** - Delete selected reminder
- **Enter** - Mark selected reminder as completed
- **Cmd+F** (macOS) / **Ctrl+F** (Windows/Linux) - Focus search box

### Notification Settings

The app will request notification permissions on first run. To manage notifications:

- **macOS**: System Preferences → Notifications & Focus → ReminderApp
- **Windows**: Settings → System → Notifications & actions
- **Linux**: Depends on desktop environment (GNOME, KDE, etc.)

## Project Structure

```
ReminderApp/
├── Models/                 # Data models
│   └── Reminder.cs        # Reminder entity
├── ViewModels/            # MVVM ViewModels
│   ├── ViewModelBase.cs   # Base ViewModel class
│   ├── MainWindowViewModel.cs
│   ├── AddReminderViewModel.cs
│   └── EditReminderViewModel.cs
├── Views/                 # Avalonia UI views
│   ├── MainWindow.axaml   # Main application window
│   ├── AddReminderWindow.axaml
│   └── EditReminderWindow.axaml
├── Services/              # Business logic services
│   ├── IReminderService.cs
│   ├── ReminderService.cs
│   ├── INotificationService.cs
│   ├── MacOSNotificationService.cs
│   ├── IReminderCheckerService.cs
│   └── ReminderCheckerService.cs
├── Data/                  # Data access layer
│   └── ReminderDbContext.cs
├── App.axaml              # Application configuration
├── Program.cs             # Entry point
└── ReminderApp.csproj     # Project file
```

## Development

### Architecture

The application follows the **MVVM (Model-View-ViewModel)** pattern:

- **Models**: Data entities and business logic
- **Views**: User interface (Avalonia XAML)
- **ViewModels**: Presentation logic and data binding
- **Services**: Business logic and external integrations

### Key Technologies

- **.NET 8.0** - Modern, cross-platform runtime
- **Avalonia UI** - Cross-platform UI framework
- **Entity Framework Core** - Object-relational mapping
- **SQLite** - Lightweight, embedded database
- **ReactiveUI** - Reactive programming patterns

### Adding New Features

1. **Create the Model** (if needed)

   - Add properties and validation attributes
   - Update database context if necessary

2. **Create the Service Interface**

   - Define the contract for the new functionality
   - Follow existing naming conventions

3. **Implement the Service**

   - Add business logic and data access
   - Include proper error handling

4. **Create the ViewModel**

   - Add properties and commands
   - Implement data binding logic

5. **Create the View**
   - Design the XAML interface
   - Bind to ViewModel properties

### Database Migrations

When changing the data model:

1. **Create Migration**

   ```bash
   dotnet ef migrations add MigrationName
   ```

2. **Update Database**
   ```bash
   dotnet ef database update
   ```

## Troubleshooting

### Common Issues

1. **App Won't Start**

   - Verify .NET 8.0 is installed: `dotnet --version`
   - Check for missing dependencies: `dotnet restore`
   - Review console output for error messages

2. **Notifications Not Working**

   - Check system notification permissions
   - Ensure the app has necessary entitlements
   - Restart the application after permission changes

3. **Database Errors**

   - Delete the database file and restart (data will be lost)
   - Check file permissions in the Application Data folder
   - Verify SQLite is working: `dotnet add package Microsoft.Data.Sqlite`

4. **UI Rendering Issues**
   - Update graphics drivers
   - Try different Avalonia themes
   - Check for conflicting system themes

### Debug Mode

Run with verbose logging:

```bash
dotnet run --verbosity detailed
```

### Log Files

The application logs to the console. For production builds, consider adding a proper logging framework like Serilog or NLog.

## Contributing

1. **Fork the Repository**
2. **Create a Feature Branch**: `git checkout -b feature/amazing-feature`
3. **Commit Changes**: `git commit -m 'Add amazing feature'`
4. **Push to Branch**: `git push origin feature/amazing-feature`
5. **Open a Pull Request**

### Development Guidelines

- Follow C# coding conventions
- Add XML documentation for public APIs
- Include unit tests for new functionality
- Update documentation for user-facing changes
- Test on multiple platforms when possible

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Acknowledgments

- **Avalonia UI Team** - Cross-platform UI framework
- **Microsoft** - .NET platform and Entity Framework
- **SQLite Team** - Embedded database engine

## Support

For issues and questions:

1. **Check the Troubleshooting section**
2. **Search existing issues**
3. **Create a new issue** with detailed information
4. **Include system information** and error messages

---

**Happy Reminding!** 📅⏰
