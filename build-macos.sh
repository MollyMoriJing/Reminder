#!/bin/bash

# Daily Reminder App - macOS Build Script
# This script builds and packages the application for macOS

set -e  # Exit on any error

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration
PROJECT_NAME="ReminderApp"
BUILD_CONFIG="Release"
TARGET_FRAMEWORK="net8.0"
RUNTIME_ID="osx-x64"
SELF_CONTAINED="true"
PUBLISH_DIR="bin/Release/net8.0/osx-x64/publish"
OUTPUT_NAME="DailyReminderApp"

echo -e "${BLUE}🚀 Daily Reminder App - macOS Build Script${NC}"
echo "================================================"

# Check if .NET is installed
if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}❌ .NET SDK not found. Please install .NET 8.0 SDK first.${NC}"
    echo "Visit: https://dotnet.microsoft.com/download"
    exit 1
fi

# Check .NET version
DOTNET_VERSION=$(dotnet --version)
echo -e "${GREEN}✅ .NET SDK version: $DOTNET_VERSION${NC}"

# Clean previous builds
echo -e "${YELLOW}🧹 Cleaning previous builds...${NC}"
dotnet clean
rm -rf bin/ obj/

# Restore dependencies
echo -e "${YELLOW}📦 Restoring dependencies...${NC}"
dotnet restore

# Build the project
echo -e "${YELLOW}🔨 Building project...${NC}"
dotnet build -c $BUILD_CONFIG

# Run tests if they exist
if [ -d "Tests" ] || [ -f "*.Tests.csproj" ]; then
    echo -e "${YELLOW}🧪 Running tests...${NC}"
    dotnet test -c $BUILD_CONFIG
else
    echo -e "${BLUE}ℹ️  No tests found, skipping...${NC}"
fi

# Publish the application
echo -e "${YELLOW}📤 Publishing application...${NC}"
dotnet publish \
    -c $BUILD_CONFIG \
    -r $RUNTIME_ID \
    --self-contained $SELF_CONTAINED \
    -p:PublishTrimmed=true \
    -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true

# Check if publish was successful
if [ ! -d "$PUBLISH_DIR" ]; then
    echo -e "${RED}❌ Publish failed. Output directory not found.${NC}"
    exit 1
fi

echo -e "${GREEN}✅ Application published successfully!${NC}"

# Create application bundle
echo -e "${YELLOW}📱 Creating macOS application bundle...${NC}"
APP_BUNDLE_DIR="$PROJECT_NAME.app"
CONTENTS_DIR="$APP_BUNDLE_DIR/Contents"
MACOS_DIR="$CONTENTS_DIR/MacOS"
RESOURCES_DIR="$CONTENTS_DIR/Resources"

# Remove existing bundle
rm -rf "$APP_BUNDLE_DIR"

# Create bundle structure
mkdir -p "$MACOS_DIR"
mkdir -p "$RESOURCES_DIR"

# Copy published files
cp -r "$PUBLISH_DIR"/* "$MACOS_DIR/"

# Create Info.plist
cat > "$CONTENTS_DIR/Info.plist" << EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleExecutable</key>
    <string>$PROJECT_NAME</string>
    <key>CFBundleIdentifier</key>
    <string>com.reminderapp.daily</string>
    <key>CFBundleName</key>
    <string>Daily Reminder App</string>
    <key>CFBundleDisplayName</key>
    <string>Daily Reminder App</string>
    <key>CFBundleVersion</key>
    <string>1.0.0</string>
    <key>CFBundleShortVersionString</key>
    <string>1.0.0</string>
    <key>CFBundlePackageType</key>
    <string>APPL</string>
    <key>CFBundleSignature</key>
    <string>????</string>
    <key>LSMinimumSystemVersion</key>
    <string>10.15</string>
    <key>NSHighResolutionCapable</key>
    <true/>
    <key>NSRequiresAquaSystemAppearance</key>
    <false/>
</dict>
</plist>
EOF

# Make the executable executable
chmod +x "$MACOS_DIR/$PROJECT_NAME"

echo -e "${GREEN}✅ macOS application bundle created: $APP_BUNDLE_DIR${NC}"

# Create DMG if create-dmg is available
if command -v create-dmg &> /dev/null; then
    echo -e "${YELLOW}💾 Creating DMG package...${NC}"
    DMG_NAME="${OUTPUT_NAME}.dmg"
    
    create-dmg \
        --volname "Daily Reminder App" \
        --window-pos 200 120 \
        --window-size 800 400 \
        --icon-size 100 \
        --icon "$APP_BUNDLE_DIR" 200 190 \
        --hide-extension "$APP_BUNDLE_DIR" \
        --app-drop-link 600 185 \
        "$DMG_NAME" \
        "$APP_BUNDLE_DIR"
    
    echo -e "${GREEN}✅ DMG package created: $DMG_NAME${NC}"
else
    echo -e "${BLUE}ℹ️  create-dmg not found. Install with: brew install create-dmg${NC}"
    echo -e "${BLUE}ℹ️  You can manually create a DMG or distribute the .app bundle${NC}"
fi

# Display build summary
echo ""
echo -e "${GREEN}🎉 Build completed successfully!${NC}"
echo "================================================"
echo -e "${BLUE}📁 Application bundle: $APP_BUNDLE_DIR${NC}"
if [ -f "${OUTPUT_NAME}.dmg" ]; then
    echo -e "${BLUE}💾 DMG package: ${OUTPUT_NAME}.dmg${NC}"
fi
echo -e "${BLUE}📂 Published files: $PUBLISH_DIR${NC}"
echo ""
echo -e "${YELLOW}🚀 To run the application:${NC}"
echo "   open $APP_BUNDLE_DIR"
echo ""
echo -e "${YELLOW}📱 To install the application:${NC}"
echo "   Drag $APP_BUNDLE_DIR to your Applications folder"
echo ""
echo -e "${GREEN}Happy Reminding! 📅⏰${NC}"
