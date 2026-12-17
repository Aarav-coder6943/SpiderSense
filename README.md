# SpiderSense — Windows Animated Screensaver

A cinematic Spider-Man-inspired animated screensaver for Windows 10/11. Features a futuristic Spider-Sense / Parker workstation interface with dark nighttime city aesthetics, animated web effects, Spider-Man silhouette swinging, and a HUD overlay with real-time status displays.

![Theme](https://img.shields.io/badge/Theme-Spider--Sense-red) ![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-blue) ![Framework](https://img.shields.io/badge/Framework-.NET%208%20%2B%20WPF-purple)


## Screenshots

![SpiderSense - screensaver in demo mode](docs/screenshots/speider_saver.png)

## Features

- **Dark City Skyline** - Animated nighttime city with parallax scrolling and illuminated windows
- **Spider-Man Silhouette** - Stylized spider-themed character swinging through the scene
- **Web Effects** - Animated webs that grow and fade organically
- **HUD Overlay** - Real-time Spider-Sense interface with status displays
- **Random Events** - Spider-sense detection, system scans, web generation
- **Multi-Monitor Support** - Same or independent animation per display
- **Configuration UI** - Easy-to-use settings window
- **Lightweight** - GPU-accelerated, low CPU usage, stable

## Screensaver Commands

| Command | Description |
|---------|-------------|
| `/s` | Launch screensaver (full screen) |
| `/c` | Open configuration window |
| `/p <HWND>` | Preview mode (embedded in settings) |
| `/d` | Development/demo mode (windowed) |

## Quick Start

### 1. Build

```batch
# Requires .NET 8 SDK
build.bat
```

### 2. Test (Demo Mode)

```batch
build\publish\SpiderSense.scr /d
```

### 3. Install

```batch
# Run as Administrator
installer\Install.bat
```

### 4. Uninstall

```batch
# Run as Administrator
installer\Uninstall.bat
```

## Configuration

Access via Windows Settings:
1. Right-click Desktop > Personalize
2. Go to Lock Screen > Screen saver settings
3. Select "SpiderSense" from dropdown
4. Click "Settings" to configure

Or run: `%WINDIR%\System32\SpiderSense.scr /c`

### Settings

| Setting | Options |
|---------|---------|
| Theme | Spider-Sense, Dark HUD, Minimal Web |
| Animation | Low, Medium, High |
| Spider Events | Enabled / Disabled |
| Web Effects | Enabled / Disabled |
| Sound | Enabled / Disabled (OFF by default) |
| HUD | Enabled / Disabled |
| Multi-Monitor | Same animation / Independent |

Settings are saved to: `%LOCALAPPDATA%\SpiderSense\settings.json`

## Project Structure

```
SpiderSense/
├── src/
│   ├── SpiderSense/              # Main screensaver
│   │   ├── Core/
│   │   │   ├── Program.cs        # Entry point, command-line parsing
│   │   │   └── Settings.cs       # Configuration model and persistence
│   │   ├── Rendering/
│   │   │   ├── RenderEngine.cs   # Animation loop, FPS control
│   │   │   ├── CityRenderer.cs   # City skyline and windows
│   │   │   ├── ParticleSystem.cs # Ambient particles
│   │   │   ├── WebRenderer.cs    # Web generation and animation
│   │   │   ├── SpiderManRenderer.cs # Spider-Man silhouette
│   │   │   └── HudRenderer.cs    # HUD overlay and status
│   │   ├── Events/
│   │   │   └── EventManager.cs   # Random event system
│   │   ├── Screensaver/
│   │   │   ├── ScreensaverWindow.xaml.cs # Main window
│   │   │   └── PreviewWindow.xaml.cs     # Preview mode
│   │   └── ConfigWindow.xaml.cs  # Settings UI
│   └── SpiderSense.Config/       # Standalone config tool
├── installer/
│   ├── Install.bat
│   └── Uninstall.bat
├── assets/
│   └── graphics/
├── SpiderSense.sln
└── build.bat
```

## Architecture

### Technology Stack
- **Language**: C# 12
- **Framework**: .NET 8 with WPF
- **Rendering**: WPF DrawingVisual + RenderTargetBitmap
- **Target**: Windows 10/11 x64

### Windows .scr Integration
- Compiled as `.exe` then renamed to `.scr`
- Supports all standard screensaver command-line arguments
- Uses Windows registry for screensaver registration
- Works with Windows Screen Saver Settings dialog

### Rendering Strategy
- DispatcherTimer-based render loop (60 FPS max)
- DrawingVisual for efficient GPU-accelerated rendering
- RenderTargetBitmap for frame composition
- Dynamic FPS reduction based on settings

### Multi-Monitor Support
- Same animation: Single window covers all displays
- Independent: Separate windows per monitor with unique animations

## Performance

- **CPU Usage**: 1-5% idle, 5-15% during animations
- **Memory**: ~50-80 MB typical
- **FPS**: 30-60 FPS (configurable)
- **GPU**: Hardware-accelerated via WPF

## Compatibility

- Windows 10 (1903+)
- Windows 11
- 64-bit only
- .NET 8 Runtime required (or self-contained build)
- DPI scaling supported
- Multiple resolutions and aspect ratios

## Troubleshooting

### Screensaver doesn't appear in Windows settings
- Ensure `SpiderSense.scr` is in `%WINDIR%\System32`
- Restart the Screen Saver Settings dialog

### High CPU usage
- Set Animation level to "Low" in settings
- Close other GPU-intensive applications

### Black screen on launch
- Update graphics drivers
- Ensure .NET 8 Runtime is installed

### Mouse/keyboard doesn't exit
- Move mouse significantly (more than 15 pixels)
- Click anywhere on screen
- Press any key

### Configuration not saving
- Check `%LOCALAPPDATA%\SpiderSense\` folder exists
- Ensure write permissions

## License

MIT License - See LICENSE file for details.

## Credits

Original Spider-Man-inspired design. All graphics are procedurally generated - no copyrighted assets used.

---

**About the author:** I'm Aarav, a 15-year-old developer, and this project is one of my self-taught experiments. Found a bug or have an idea? Open an issue — I'd love to hear it.