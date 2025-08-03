# File Name Shortener

A powerful Windows Forms application for batch renaming and organizing files with advanced features including dark mode, music metadata extraction, and comprehensive file name processing options.

## 🚀 Features

### Core Functionality
- **Batch File Renaming** - Process multiple files at once
- **Truncate File Names** - Limit file names to specified length
- **Remove Special Characters** - Clean up problematic characters
- **Replace Spaces** - Convert spaces to underscores
- **Sequential Numbering** - Add 001_, 002_, etc. prefixes

### Advanced Features
- **🎵 Music Metadata Extraction** - Extract Artist - Title from music files (MP3, FLAC, M4A, AAC, OGG, WMA, WAV)
- **🔤 Case Conversion** - Convert to lowercase, UPPERCASE, Title Case, or camelCase
- **🌙 Dark Mode** - Toggle between light and dark themes
- **📁 Backup Creation** - Create backup copies before renaming
- **↶ Undo Functionality** - Reverse the last batch operation

### Safety & Usability
- **Progress Tracking** - Visual progress bar and real-time logging
- **Conflict Resolution** - Automatic handling of duplicate file names
- **Error Handling** - Graceful error reporting and recovery
- **Dual Mode Support** - GUI and command-line interfaces

## 📋 Requirements

- .NET 6.0 or later
- Windows OS
- TagLibSharp (automatically installed via NuGet)

## 🛠️ Installation

1. Clone the repository:
```bash
git clone https://github.com/[username]/file-name-shortener.git
cd file-name-shortener
```

2. Build the project:
```bash
dotnet build
```

3. Run the application:
```bash
dotnet run
```

## 💻 Usage

### GUI Mode
Run without arguments to launch the graphical interface:
```bash
dotnet run
```

### Command Line Mode
Use command-line arguments for automated processing:
```bash
# Truncate file names to 30 characters
dotnet run truncate C:\MyFiles 30

# Remove spaces from file names
dotnet run remove-spaces C:\MyFiles

# Add sequential numbers
dotnet run number C:\MyFiles

# Clean all file names (comprehensive cleanup)
dotnet run clean C:\MyFiles
```

## 🎨 Screenshots

### Light Mode
The application features a clean, modern interface with intuitive controls for all file renaming operations.

### Dark Mode
Toggle to dark mode for comfortable use in low-light environments with full theme consistency across all controls.

## 🎵 Music File Support

The application can extract metadata from various music formats:
- **MP3** - Most common format
- **FLAC** - Lossless audio
- **M4A/AAC** - Apple/iTunes format
- **OGG** - Open source format
- **WMA** - Windows Media Audio
- **WAV** - Uncompressed audio

When enabled, the tool will rename music files to "Artist - Title" format based on embedded metadata.

## 🔧 Case Conversion Options

- **lowercase** - converts everything to lowercase
- **UPPERCASE** - CONVERTS EVERYTHING TO UPPERCASE
- **Title Case** - Converts To Title Case Format
- **camelCase** - convertsToThisCamelCaseFormat

## 🛡️ Safety Features

- **Backup Creation** - Optional backup of original files before renaming
- **Undo Functionality** - Reverse the last batch operation
- **Conflict Resolution** - Automatic numbering for duplicate names
- **Error Logging** - Detailed logging of all operations and errors

## 🏗️ Architecture

- **MainForm.cs** - GUI implementation with WinForms
- **FileNameShortener.cs** - Core logic and console mode
- **TagLibSharp** - Music metadata extraction library

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🐛 Known Issues

- Music metadata extraction requires files to have embedded tags
- Some special characters may not display correctly in certain system configurations
- Large batch operations may take time depending on file count and system performance

## 🔮 Future Enhancements

- Recursive folder processing
- Custom rename patterns/templates
- File filtering by type/size/date
- Batch extension changes
- Preview mode before applying changes
- Save/load operation presets

## 📞 Support

If you encounter any issues or have feature requests, please open an issue on GitHub.

---

**Made with ❤️ for efficient file management**