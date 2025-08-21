# macOS Setup Guide for Daily Reminder App

This guide provides detailed instructions for setting up, developing, and deploying the Daily Reminder App on macOS.

## Prerequisites

### 1. Install .NET 8.0 SDK

1. **Download .NET 8.0 SDK**

   - Visit [Microsoft .NET Downloads](https://dotnet.microsoft.com/download)
   - Download the macOS x64 installer
   - Run the installer and follow the prompts

2. **Verify Installation**

   ```bash
   dotnet --version
   # Should output: 8.0.x
   ```

3. **Install .NET Tools** (optional but recommended)
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet tool install --global dotnet-format
   ```

### 2. Install Development Tools

1. **Install Xcode Command Line Tools**

   ```bash
   xcode-select --install
   ```

   - This installs essential development tools including git, make, and compilers
   - Follow the installation prompts

2. **Install Visual Studio Code** (recommended)

   - Download from [code.visualstudio.com](https://code.visualstudio.com/)
   - Install the C# extension for Avalonia development

3. **Alternative: Install Visual Studio for Mac**
   - Download from [visualstudio.microsoft.com](https://visualstudio.microsoft.com/vs/mac/)
   - Install the .NET workload

### 3. Install Git (if not already installed)

```bash
git --version
# If not installed, it will prompt you to install Xcode Command Line Tools
```

## Development Setup

### 1. Clone and Setup Project

```bash
# Clone the repository
git clone <repository-url>
cd ReminderApp

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

### 2. IDE Configuration

#### Visual Studio Code

1. **Install Extensions**

   - C# Dev Kit (Microsoft)
   - Avalonia for VS Code (Avalonia Team)
   - C# Extensions (JosKreativ)

2. **Configure C# Settings**
   ```json
   // .vscode/settings.json
   {
     "omnisharp.useModernNet": true,
     "dotnet.defaultSolution": "ReminderApp.csproj"
   }
   ```

#### Visual Studio for Mac

1. **Open the Solution**

   - File → Open → Select `ReminderApp.csproj`
   - Wait for project restoration

2. **Configure Build Settings**
   - Right-click project → Options
   - Set target framework to .NET 8.0
   - Enable nullable reference types

### 3. Database Setup

The application automatically creates its SQLite database on first run. The database is stored in:

```bash
~/Library/Application Support/ReminderApp/reminders.db
```

To reset the database:

```bash
rm ~/Library/Application\ Support/ReminderApp/reminders.db
```

## Building and Running

### 1. Development Build

```bash
# Debug build
dotnet build

# Release build
dotnet build -c Release
```

### 2. Running the Application

```bash
# Run from source
dotnet run

# Run release build
dotnet run -c Release

# Run with specific configuration
dotnet run --configuration Release
```

### 3. Creating Standalone Executable

```bash
# Publish for macOS (Intel)
dotnet publish -c Release -r osx-x64 --self-contained true

# Publish for macOS (Apple Silicon)
dotnet publish -c Release -r osx-arm64 --self-contained true

# Publish for both architectures
dotnet publish -c Release -r osx-x64 --self-contained true
dotnet publish -c Release -r osx-arm64 --self-contained true
```

The published application will be in:

```
bin/Release/net8.0/osx-x64/publish/
```

## macOS-Specific Features

### 1. Notifications

The app uses macOS native notifications. To ensure proper functionality:

1. **Grant Notification Permissions**

   - System Preferences → Notifications & Focus
   - Find "ReminderApp" in the list
   - Enable notifications and sounds

2. **Notification Center**
   - Notifications appear in the Notification Center
   - Click notifications to bring the app to front

### 2. System Integration

1. **App Icon in Dock**

   - The app appears in the Dock when running
   - Right-click for additional options

2. **Menu Bar Integration** (Future Enhancement)
   - Could be extended to show in menu bar
   - Quick access to today's reminders

### 3. File Permissions

The app needs access to:

- Application Support folder (for database)
- System sounds (for notifications)
- User's home directory

These permissions are typically granted automatically.

## Troubleshooting

### Common macOS Issues

1. **"dotnet command not found"**

   ```bash
   # Add .NET to PATH
   export PATH=$PATH:$HOME/.dotnet

   # Add to ~/.zshrc or ~/.bash_profile
   echo 'export PATH=$PATH:$HOME/.dotnet' >> ~/.zshrc
   source ~/.zshrc
   ```

2. **Permission Denied Errors**

   ```bash
   # Check file permissions
   ls -la ~/Library/Application\ Support/

   # Fix permissions if needed
   chmod 755 ~/Library/Application\ Support/ReminderApp
   ```

3. **Avalonia Rendering Issues**

   - Update macOS to latest version
   - Check graphics drivers
   - Try different Avalonia themes

4. **Database Lock Errors**
   ```bash
   # Close the app completely
   # Delete the database file
   rm ~/Library/Application\ Support/ReminderApp/reminders.db
   # Restart the app
   ```

### Debug Information

1. **Enable Verbose Logging**

   ```bash
   dotnet run --verbosity detailed
   ```

2. **Check System Logs**

   ```bash
   # View system logs
   log show --predicate 'process == "ReminderApp"' --last 1h
   ```

3. **Console Output**
   - Run from Terminal to see console output
   - Check for error messages and stack traces

## Performance Optimization

### 1. Build Optimizations

```bash
# Optimized release build
dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishTrimmed=true -p:PublishSingleFile=true
```

### 2. Runtime Optimizations

- The app automatically optimizes for macOS
- Uses native macOS UI components where possible
- Efficient database queries with Entity Framework

### 3. Memory Management

- Automatic garbage collection
- Efficient data binding with Avalonia
- Minimal memory footprint (~50-100MB)

## Deployment

### 1. Create DMG Package

1. **Install create-dmg**

   ```bash
   brew install create-dmg
   ```

2. **Create DMG**
   ```bash
   create-dmg \
     --volname "Daily Reminder App" \
     --window-pos 200 120 \
     --window-size 800 400 \
     --icon-size 100 \
     --icon "ReminderApp.app" 200 190 \
     --hide-extension "ReminderApp.app" \
     --app-drop-link 600 185 \
     "DailyReminderApp.dmg" \
     "ReminderApp.app"
   ```

### 2. Code Signing (Recommended for Distribution)

1. **Get Apple Developer Account**

   - Sign up at [developer.apple.com](https://developer.apple.com)

2. **Create Developer ID Certificate**

   - Keychain Access → Certificates
   - Request certificate from Apple

3. **Sign the App**
   ```bash
   codesign --deep --force --verify --verbose --sign "Developer ID Application: Your Name" ReminderApp.app
   ```

### 3. Notarization (Required for macOS Catalina+)

1. **Upload for Notarization**

   ```bash
   xcrun altool --notarize-app --primary-bundle-id "com.yourcompany.reminderapp" --username "your-apple-id" --password "app-specific-password" --file "DailyReminderApp.dmg"
   ```

2. **Staple the Ticket**
   ```bash
   xcrun stapler staple "DailyReminderApp.dmg"
   ```

## Development Workflow

### 1. Daily Development

```bash
# Start development
cd ReminderApp
dotnet restore
dotnet run

# Make changes to code
# Save files - Avalonia hot reloads automatically

# Test changes
# Build and run
dotnet build && dotnet run
```

### 2. Testing

```bash
# Run tests (when added)
dotnet test

# Build in different configurations
dotnet build -c Debug
dotnet build -c Release
```

### 3. Code Quality

```bash
# Format code
dotnet format

# Check for issues
dotnet build --verbosity normal
```

## Resources

### Official Documentation

- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Avalonia UI Documentation](https://docs.avaloniaui.net/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)

### macOS Development

- [Apple Developer Documentation](https://developer.apple.com/documentation/)
- [macOS Human Interface Guidelines](https://developer.apple.com/design/human-interface-guidelines/macos/overview/themes/)

### Community

- [Avalonia UI Discord](https://discord.gg/gq3NKRS)
- [.NET Community](https://dotnet.microsoft.com/platform/community)

---

**Happy Developing on macOS!** 🍎💻
