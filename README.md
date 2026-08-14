# DSH Tray

A simple system tray application for DeepSeek Harness (DSH) that allows you to quickly start and manage DSH web service.

## Features

- 🚀 One-click to start DSH web service
- 🌐 Auto-open browser when starting
- 🔍 Smart detection of DSH service status
- 🎨 Customizable icon and notification text
- ❌ Exit button to stop DSH service and close tray

## Screenshots

![DSH Tray Screenshot](screenshot.png)

## Installation

### Option 1: Download Pre-built Binary

1. Download the latest release from [Releases](https://github.com/ouyinai/dsh-tray/releases)
2. Extract the zip file
3. Run `DSHTray.exe`

### Option 2: Build from Source

#### Prerequisites

- Windows OS
- .NET Framework 4.0 or later
- DSH installed and available in PATH

#### Build Steps

1. Clone the repository:
   ```bash
   git clone https://github.com/ouyinai/dsh-tray.git
   cd dsh-tray
   ```

2. Run the build script:
   ```bash
   build.bat
   ```

3. The compiled binary will be in the `dist` folder

## Usage

1. Double-click `DSHTray.exe` to start
2. A tray icon will appear in the system tray
3. The browser will automatically open DSH web interface
4. Right-click the tray icon to see options:
   - **Open DSH**: Start DSH web service (only available when DSH is not running)
   - **Exit**: Stop DSH service and close the tray

## Configuration

You can customize the app name and notification text by editing `config.txt`:

```
My DSH Assistant
Welcome to DSH!
```

The first line is the app name, and the second line is the notification text.

## Custom Icon

To use a custom icon:

1. Prepare a `.ico` file (recommended size: 32x32 or 64x64)
2. Name it `icon.ico`
3. Place it in the same folder as `DSHTray.exe`

## How It Works

- The app runs in the system tray and monitors port 3080
- When you click "Open DSH", it starts `dsh web` command in the background
- After a short delay, it opens the browser to `http://127.0.0.1:3080`
- The app checks the service status only when you open the menu (not real-time monitoring)
- When you click "Exit", it kills all Node.js processes and closes the tray

## License

MIT License

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Acknowledgments

- Built for the DSH community
- Inspired by the need for a simple DSH management tool
