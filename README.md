# Sysora

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6?style=flat-square&logo=windows)](https://technoto.org)
[![Framework](https://img.shields.io/badge/.NET-WPF%20%2F%20C%23-512BD4?style=flat-square&logo=dotnet)](https://technoto.org)
[![License](https://img.shields.io/badge/License-Open%20Source-2EA44F?style=flat-square)](LICENSE)
[![Developer](https://img.shields.io/badge/By-Technoto-111827?style=flat-square)](https://technoto.org)

**Sysora** is a free, lightweight, and open-source Windows optimization, privacy, and system cleanup utility built with C# and WPF by **[Technoto](https://technoto.org)**.

Designed with transparency and safety in mind, Sysora inspects your live Windows configuration, classifies every tweak by risk level (`Safe` or `Careful`), and lets you apply or revert changes back to Windows defaults with a single click.

---

## Key Features

### 1. Reversible System Tweaks
Sysora organizes system optimizations into three clear categories, reading real-time registry and system states rather than relying on cached flags:

#### Performance
| Tweak | Description | Risk Level |
| :--- | :--- | :---: |
| **Faster Menus** | Reduces menu open delay from `400 ms` to `100 ms`. | `Safe` |
| **No Startup App Delay** | Eliminates the ~10-second desktop app launch delay after login. | `Safe` |
| **Disable Game DVR Recording** | Stops background screen capture that impacts FPS and RAM in games. | `Safe` |
| **Stop Background Apps** | Prevents Microsoft Store apps from running when not actively used. | `Safe` |
| **Disable Transparency Effects** | Reduces GPU and memory overhead, especially on low-end hardware. | `Safe` |
| **Faster Shutdown** | Shortens service stop timeout at shutdown from `5 s` to `2 s`. | `Careful` |
| **Disable Hibernation** | Removes `hiberfil.sys` via `powercfg` to reclaim several GB of storage (also disables Fast Startup). | `Careful` |

#### Privacy
| Tweak | Description | Risk Level |
| :--- | :--- | :---: |
| **Disable Advertising ID** | Prevents apps from using a per-user advertising ID for profiling. | `Safe` |
| **Minimize Telemetry** | Sets Windows diagnostic data collection to the lowest level supported by your edition. | `Safe` |
| **Disable Activity History** | Stops Windows from collecting your app and file activity timeline. | `Safe` |
| **Disable Windows Tips & Suggestions** | Removes promoted apps and suggestions from Start and Settings. | `Safe` |
| **Disable Bing in Start Search** | Keeps Start menu searches local, faster, and more private. | `Safe` |
| **Disable Error Reporting** | Prevents Windows crash reports from being sent to Microsoft. | `Safe` |
| **Download Updates from Microsoft Only** | Disables peer-to-peer (P2P) Delivery Optimization sharing to save bandwidth. | `Safe` |

#### Usability
| Tweak | Description | Risk Level |
| :--- | :--- | :---: |
| **Show File Extensions** | Always displays extensions (`.exe`, `.pdf`, etc.) to protect against disguised files. | `Safe` |
| **Open Explorer to This PC** | Opens File Explorer directly to **This PC** instead of Quick Access. | `Safe` |

---

### 2. Startup Manager
- View startup programs configured for both **Current User** (`HKCU\...\Run`) and **All Users** (`HKLM\...\Run`).
- Enable or disable startup entries safely via Windows `StartupApproved` flags without deleting the underlying registry keys.

### 3. System Junk & Temp Cleaner
Calculates reclaimable disk space before cleaning and automatically skips locked or in-use files:
- **User Temporary Files** (`%TEMP%`)
- **Windows Temporary Files** (`%WINDIR%\Temp`)
- **Crash Dumps** (`%LOCALAPPDATA%\CrashDumps`)
- **Thumbnail Cache** (`thumbcache_*.db`)
- **Windows Error Reports** (`%PROGRAMDATA%\Microsoft\Windows\WER`)
- **One-Click Recycle Bin Cleanup** via native Windows Shell APIs (`SHEmptyRecycleBin`)

### 4. Real-Time Memory Monitoring
- Tracks physical RAM usage (used/total GB) and overall memory load percentage in real time using native Windows APIs (`GlobalMemoryStatusEx`).

### 5. Bilingual Interface (English & Persian)
- Supports instant runtime switching between **English (LTR)** and **Persian (RTL)**, including full localization of tweak titles, descriptions, categories, and cleaner targets.
- User preferences are persisted automatically at `%LOCALAPPDATA%\Sysora\settings.json`.

---

## Project Structure

```text
Sysora.WPF/
├── Core/
│   ├── Catalog.cs              # Registry & system tweaks catalog + startup item discovery
│   ├── Cleaner.cs              # Disk space calculation and safe temp/cache cleanup
│   ├── Native.cs               # P/Invoke wrappers (GlobalMemoryStatusEx, SHEmptyRecycleBin)
│   └── Tweak.cs                # Observable tweak model with state refresh & error-safe toggling
├── Services/
│   ├── LocalizationService.cs  # Runtime EN/FA resource switching & catalog translation
│   └── SettingsService.cs      # Persistent JSON configuration management
├── Localization/
│   ├── Strings.en.xaml         # English UI strings
│   └── Strings.fa.xaml         # Persian UI strings
├── Resources/
│   └── Theme.xaml              # Application styling and theme definitions
└── Views/
    └── MainWindow.xaml         # Primary desktop user interface
```

---

## Getting Started

### Prerequisites
- **OS:** Windows 10 or Windows 11
- **SDK / Runtime:** .NET Desktop Runtime / .NET SDK (WPF)
- **Permissions:** Running as **Administrator** is recommended so Sysora can apply machine-wide (`HKLM`) tweaks, toggle hibernation, and clean system-level temporary folders.

### Build & Run

```bash
# Clone the repository
git clone [https://github.com/mahdi-yadi/Sysora.git](https://github.com/mahdi-yadi/Sysora.git)
cd Sysora

# Restore dependencies and build
dotnet build --configuration Release

# Run the application
dotnet run --project Sysora.WPF
```

---

## Safety & Transparency
- **No Hidden Changes:** Every tweak is explicitly defined in `Core/Catalog.cs` with clear descriptions and risk indicators.
- **Fully Reversible:** Toggling any option off restores the original Windows default value or removes the custom policy key.
- **Non-Destructive Cleanup:** Active files currently in use by Windows or running applications are safely skipped during cleanup.

---

## Contributing
Contributions, bug reports, and feature suggestions are welcome!

1. Fork the repository.
2. Create a feature branch (`git checkout -b feature/your-feature`).
3. Commit your changes (`git commit -m "Add your feature"`).
4. Push to the branch (`git push origin feature/your-feature`).
5. Open a Pull Request.

---

## License
Sysora is free and open-source software developed by **[Technoto](https://technoto.org)**.  
See the `LICENSE` file in this repository for full license terms.

---

<p align="center">
  Developed with ❤️ by <a href="https://technoto.org"><strong>Technoto</strong></a>
</p>
