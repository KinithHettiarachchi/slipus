# 📊 Slipus - Payslip Generator

A modern, user-friendly Windows application for generating a per record excel report based on an excel sheet with list of records, with an intuitive interface powered by WebView2.

## 📋 Table of Contents

- [About](#-about)
- [Features](#-features)
- [Prerequisites](#-prerequisites)
- [Installation](#-installation)
- [Usage](#-usage)
- [Project Structure](#-project-structure)
- [Technologies](#-technologies)
- [Configuration](#-configuration)
- [Building from Source](#-building-from-source)
- [Troubleshooting](#-troubleshooting)
- [Contributing](#-contributing)
- [License](#-license)

## 📖 About

Slipus is a desktop application designed to streamline the process of creating, managing, and distributing employee payslips. Built with .NET 10 and Windows Forms, it provides a modern web-based UI experience through WebView2 while maintaining native application performance.

## ✨ Features

- 🎨 **Modern UI** - Clean, intuitive interface with dark theme support
- 📄 **Excel Integration** - Import and export payslip data from Excel files
- 🔄 **Automated Processing** - Batch process multiple payslips efficiently
- 💾 **Data Persistence** - Save and load application settings
- 🛡️ **Error Handling** - Comprehensive error logging and recovery
- 🖥️ **Full-Screen Support** - Maximized window by default for better productivity
- ⚡ **Performance Optimized** - Built-in memory management and garbage collection
- 📝 **Detailed Logging** - Automatic error logging for troubleshooting

## 🔧 Prerequisites

Before running Slipus, ensure you have:

- **Operating System**: Windows 10 (version 1809 or later) or Windows 11
- **Runtime**: .NET 10 Runtime ([Download here](https://dotnet.microsoft.com/download/dotnet/10.0))
- **WebView2 Runtime**: Microsoft Edge WebView2 Runtime ([Download here](https://developer.microsoft.com/microsoft-edge/webview2/))
- **Microsoft Excel** (Optional): For advanced Excel features and COM interop

## 📥 Installation

### Option 1: Pre-built Release (Recommended)

1. Download the latest release from the [Releases](../../releases) page
2. Extract the ZIP file to your desired location
3. Run `Slipus.exe`

### Option 2: Build from Source

See [Building from Source](#-building-from-source) section below.

## 🚀 Usage

1. **Launch the Application**
   ```
   Double-click Slipus.exe or run from command line
   ```

2. **First-Time Setup**
   - Configure your settings through the application interface
   - Import your employee data from Excel

3. **Generate Payslips**
   - Load your payroll data
   - Process and generate payslips
   - Export or print as needed

4. **Error Logs**
   - Check `error.log` in the application directory for any issues

## 📁 Project Structure

```
Slipus/
├── 📄 Program.cs              # Application entry point
├── 🖼️ frmMain.cs              # Main form implementation
├── 🎨 frmMain.Designer.cs     # Form designer code
├── ⚙️ SettingsService.cs      # Application settings management
├── 📊 ExcelService.cs         # Excel file operations
├── 📦 lib/                    # Runtime dependencies (auto-generated)
├── 🔧 Slipus.csproj           # Project configuration
└── 📝 error.log               # Application error logs (generated)
```

## 🛠️ Technologies

- **Framework**: .NET 10
- **UI Framework**: Windows Forms
- **Web Rendering**: Microsoft Edge WebView2
- **Excel Processing**: 
  - NPOI (v2.7.6)
  - DocumentFormat.OpenXml (v3.4.1)
  - Microsoft.Office.Interop.Excel
- **Serialization**: System.Text.Json (v10.0.5)
- **Language**: C# 14.0

## ⚙️ Configuration

Application settings are managed through the `SettingsService` class. Configuration files are stored in the application directory.

### Custom Assembly Loading

The application uses a custom assembly resolution strategy to load dependencies from the `lib` folder. This is automatically configured in `Program.cs`.

## 🔨 Building from Source

### Requirements

- Visual Studio 2022 (or later) or JetBrains Rider
- .NET 10 SDK
- Windows 10/11 SDK

### Steps

1. **Clone the Repository**
   ```bash
   git clone https://github.com/KinithHettiarachchi/slipus.git
   cd slipus
   ```

2. **Restore Dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the Project**
   ```bash
   dotnet build --configuration Release
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

### Build Output

The build process automatically:
- Compiles the application
- Moves all dependency DLLs to the `lib` subfolder
- Copies required resources (icons, etc.)

Output location: `bin/Release/net10.0-windows/`

## 🐛 Troubleshooting

### Issue: "Could not load file or assembly 'Microsoft.Web.WebView2.WinForms'"

**Solution**: Ensure WebView2 Runtime is installed. The application includes assembly resolution for the `lib` folder.

### Issue: Application doesn't start

**Solution**: 
1. Check `error.log` in the application directory
2. Ensure .NET 10 Runtime is installed
3. Verify WebView2 Runtime is installed

### Issue: Excel features not working

**Solution**: 
1. Ensure Microsoft Excel is installed (for COM interop features)
2. Check file permissions for Excel files
3. Review `error.log` for specific error messages

### Issue: Application crashes on startup

**Solution**:
1. Delete any corrupted configuration files
2. Run as Administrator (if needed)
3. Check Windows Event Viewer for detailed error information

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

### Coding Standards

- Follow C# coding conventions
- Include XML documentation for public APIs
- Add unit tests for new features
- Update README for significant changes

## 📜 License

This project is licensed under the [MIT License](LICENSE) - see the LICENSE file for details.

## 📞 Support

- 🐛 **Bug Reports**: [Open an issue](../../issues)
- 💡 **Feature Requests**: [Open an issue](../../issues)

## 🙏 Acknowledgments

- Microsoft Edge WebView2 Team
- NPOI Contributors
- Open XML SDK Contributors
- .NET Community

---

Made with ❤️ by Kinith Hettiarachchi

**⭐ Star this repository if you find it helpful!**
