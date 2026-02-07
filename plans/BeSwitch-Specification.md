# BeSwitch - Browser Selector Proxy

## Application Specification Document v2.0

---

## 1. Overview

**BeSwitch** is a Windows application that registers itself as a "browser" in the system. When set as the default browser, it intercepts all URL clicks and displays a quick selection popup, allowing the user to choose which real browser should open the link.

### Why This Approach Works

Unlike trying to change the default browser programmatically (which Microsoft actively blocks), this approach:
- ✅ **Works with Windows protection** - User manually sets BeSwitch as default once
- ✅ **Gives full control** - Choose different browsers for different links
- ✅ **No hacks required** - Uses official Windows browser registration APIs
- ✅ **Persistent** - Works until user changes the default browser

### How It Works

```
User clicks a link anywhere in Windows
        ↓
Windows launches BeSwitch (the "default browser")
        ↓
BeSwitch shows a popup with browser options
        ↓
User clicks desired browser (or it auto-selects based on rules)
        ↓
BeSwitch launches the real browser with the URL
```

---

## 2. Technical Architecture

### 2.1 Technology Stack

| Component | Technology | Rationale |
|-----------|------------|-----------|
| **Language** | C# 12 | Best Windows registry integration |
| **Framework** | .NET 8 | Modern, Native AOT support |
| **GUI** | WPF with ModernWpf | Native Windows look, fast startup |
| **Deployment** | Single-file executable | Easy distribution |

### 2.2 System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                         BeSwitch                                 │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────────────┐   │
│  │   URL        │  │   Browser    │  │   Browser            │   │
│  │   Handler    │──│   Selector   │──│   Launcher           │   │
│  │   Entry      │  │   UI         │  │   Service            │   │
│  └──────────────┘  └──────────────┘  └──────────────────────┘   │
│         │                                       │                │
│         ▼                                       ▼                │
│  ┌──────────────┐                    ┌──────────────────────┐   │
│  │   Browser    │                    │   Windows            │   │
│  │   Detection  │                    │   Process            │   │
│  │   Service    │                    │   Launch             │   │
│  └──────────────┘                    └──────────────────────┘   │
│                                                                  │
├─────────────────────────────────────────────────────────────────┤
│                    Registry Registration                         │
│  - HKLM\SOFTWARE\Clients\StartMenuInternet\BeSwitch             │
│  - HKLM\SOFTWARE\RegisteredApplications                         │
│  - HKCR\BeSwitch.Url                                            │
└─────────────────────────────────────────────────────────────────┘
```

### 2.3 Core Components

#### 2.3.1 URL Handler Entry Point
- Receives command-line arguments: `BeSwitch.exe "https://example.com"`
- Parses the URL
- Triggers the browser selector UI

#### 2.3.2 Browser Detection Service
- Scans registry for installed browsers
- Extracts browser icons, names, and executable paths
- Caches browser list for fast startup

#### 2.3.3 Browser Selector UI
- Compact popup window near cursor position
- Shows all detected browsers with icons
- Keyboard shortcuts for quick selection
- Optional: Remember choice for domain

#### 2.3.4 Browser Launcher Service
- Launches selected browser with the URL
- Handles edge cases (browser not found, etc.)

#### 2.3.5 Registration Service
- Registers BeSwitch as a browser in Windows
- Creates necessary registry keys
- Provides unregistration capability

---

## 3. Features

### 3.1 Core Features - MVP

| Feature | Description | Priority |
|---------|-------------|----------|
| **Browser Registration** | Register BeSwitch as a system browser | P0 |
| **URL Interception** | Receive URLs when clicked anywhere | P0 |
| **Browser Selector Popup** | Quick popup to choose browser | P0 |
| **Browser Detection** | Find all installed browsers | P0 |
| **Browser Launch** | Open URL in selected browser | P0 |

### 3.2 Enhanced Features - v1.1

| Feature | Description | Priority |
|---------|-------------|----------|
| **Keyboard Shortcuts** | 1-9 keys to select browsers | P1 |
| **Remember for Domain** | Auto-select browser for specific sites | P1 |
| **Last Used Default** | Remember last browser selection | P1 |
| **Incognito Option** | Open in private/incognito mode | P2 |

### 3.3 Advanced Features - v2.0

| Feature | Description | Priority |
|---------|-------------|----------|
| **URL Rules** | Regex rules for auto-browser selection | P2 |
| **Profiles** | Work vs Personal browser sets | P3 |
| **Statistics** | Track which browsers used most | P3 |
| **Timeout Auto-Select** | Auto-select default after X seconds | P2 |

---

## 4. User Interface Design

### 4.1 Browser Selector Popup

The popup appears near the mouse cursor when a URL is clicked:

```
┌────────────────────────────────────────────┐
│  Open with...                          [×] │
├────────────────────────────────────────────┤
│                                            │
│  [1] 🌐 Google Chrome                      │
│                                            │
│  [2] 🦊 Mozilla Firefox                    │
│                                            │
│  [3] 🌊 Microsoft Edge                     │
│                                            │
│  [4] 🔒 Brave Browser                      │
│                                            │
├────────────────────────────────────────────┤
│  ☐ Remember for example.com               │
│                                            │
│  URL: https://example.com/page             │
└────────────────────────────────────────────┘
```

### 4.2 Settings Window (accessed via system tray)

```
┌──────────────────────────────────────────────────────┐
│  BeSwitch Settings                           [─][×]  │
├──────────────────────────────────────────────────────┤
│                                                      │
│  General                                             │
│  ─────────────────────────────────────               │
│  ☑ Start with Windows                               │
│  ☑ Show keyboard shortcuts                          │
│  ☐ Auto-select last used browser after 3 seconds    │
│                                                      │
│  Default Browser                                     │
│  ─────────────────────────────────────               │
│  Fallback browser: [Google Chrome        ▼]         │
│                                                      │
│  Domain Rules                                        │
│  ─────────────────────────────────────               │
│  github.com        → Firefox                [Edit]  │
│  docs.google.com   → Chrome                 [Edit]  │
│  linkedin.com      → Edge                   [Edit]  │
│                                [+ Add Rule]         │
│                                                      │
│  Registration                                        │
│  ─────────────────────────────────────               │
│  Status: ✓ Registered as system browser             │
│  [Unregister BeSwitch]                              │
│                                                      │
└──────────────────────────────────────────────────────┘
```

---

## 5. Windows Browser Registration

### 5.1 Required Registry Keys

To register as a browser, BeSwitch must create these registry entries:

#### Main Browser Registration
```
HKEY_LOCAL_MACHINE\SOFTWARE\Clients\StartMenuInternet\BeSwitch
    (Default) = "BeSwitch - Browser Selector"
    
HKEY_LOCAL_MACHINE\SOFTWARE\Clients\StartMenuInternet\BeSwitch\Capabilities
    ApplicationName = "BeSwitch"
    ApplicationDescription = "Choose your browser for each link"
    ApplicationIcon = "C:\Path\To\BeSwitch.exe,0"
    
HKEY_LOCAL_MACHINE\SOFTWARE\Clients\StartMenuInternet\BeSwitch\Capabilities\URLAssociations
    http = "BeSwitch.Url"
    https = "BeSwitch.Url"
    
HKEY_LOCAL_MACHINE\SOFTWARE\Clients\StartMenuInternet\BeSwitch\DefaultIcon
    (Default) = "C:\Path\To\BeSwitch.exe,0"
    
HKEY_LOCAL_MACHINE\SOFTWARE\Clients\StartMenuInternet\BeSwitch\shell\open\command
    (Default) = "\"C:\Path\To\BeSwitch.exe\" \"%1\""
```

#### URL Protocol Handler
```
HKEY_CLASSES_ROOT\BeSwitch.Url
    (Default) = "BeSwitch URL"
    URL Protocol = ""
    
HKEY_CLASSES_ROOT\BeSwitch.Url\DefaultIcon
    (Default) = "C:\Path\To\BeSwitch.exe,0"
    
HKEY_CLASSES_ROOT\BeSwitch.Url\shell\open\command
    (Default) = "\"C:\Path\To\BeSwitch.exe\" \"%1\""
```

#### Registered Applications
```
HKEY_LOCAL_MACHINE\SOFTWARE\RegisteredApplications
    BeSwitch = "SOFTWARE\Clients\StartMenuInternet\BeSwitch\Capabilities"
```

### 5.2 Registration Process

1. **Installer/First Run**: Creates registry keys (requires admin for HKLM)
2. **User Action**: User goes to Settings → Default Apps → Web Browser → BeSwitch
3. **Done**: All URL clicks now go through BeSwitch

---

## 6. Project Structure

```
BeSwitch/
├── src/
│   └── BeSwitch/
│       ├── App.xaml
│       ├── App.xaml.cs
│       ├── Program.cs                    # Entry point, URL handling
│       ├── Windows/
│       │   ├── BrowserSelectorWindow.xaml
│       │   ├── BrowserSelectorWindow.xaml.cs
│       │   ├── SettingsWindow.xaml
│       │   └── SettingsWindow.xaml.cs
│       ├── ViewModels/
│       │   ├── BrowserSelectorViewModel.cs
│       │   └── SettingsViewModel.cs
│       ├── Models/
│       │   ├── Browser.cs
│       │   ├── DomainRule.cs
│       │   └── AppSettings.cs
│       ├── Services/
│       │   ├── BrowserDetectionService.cs
│       │   ├── BrowserLauncherService.cs
│       │   ├── RegistrationService.cs
│       │   ├── SettingsService.cs
│       │   └── DomainRulesService.cs
│       ├── Helpers/
│       │   └── IconExtractor.cs
│       └── BeSwitch.csproj
├── installer/
│   └── setup.iss                         # Inno Setup script
├── plans/
│   └── BeSwitch-Specification.md
├── README.md
└── BeSwitch.sln
```

---

## 7. User Flow

### 7.1 First-Time Setup

```mermaid
flowchart TD
    A[User runs BeSwitch installer] --> B[Installer creates registry keys]
    B --> C[Installer opens Windows Settings]
    C --> D[User selects BeSwitch as default browser]
    D --> E[Setup complete]
```

### 7.2 Normal Usage

```mermaid
flowchart TD
    A[User clicks a link anywhere] --> B[Windows launches BeSwitch.exe with URL]
    B --> C{Domain rule exists?}
    C -->|Yes| D[Launch configured browser]
    C -->|No| E[Show browser selector popup]
    E --> F[User selects browser]
    F --> G{Remember for domain?}
    G -->|Yes| H[Save domain rule]
    G -->|No| I[Skip]
    H --> D
    I --> D
    D --> J[Browser opens with URL]
```

---

## 8. Development Phases

### Phase 1: Core MVP
- [ ] Project setup with .NET 8 WPF
- [ ] Browser detection service
- [ ] Browser selector popup window
- [ ] URL command-line parsing
- [ ] Browser launcher service
- [ ] Registration service with registry keys

### Phase 2: Polish
- [ ] Keyboard shortcuts 1-9 for selection
- [ ] Remember for domain functionality
- [ ] System tray icon with settings
- [ ] Modern UI styling

### Phase 3: Distribution
- [ ] Inno Setup installer with admin elevation
- [ ] Auto-open Settings after install
- [ ] README and documentation

### Phase 4: Enhanced Features
- [ ] Domain rules management
- [ ] Incognito/private mode option
- [ ] Auto-select timeout
- [ ] Statistics tracking

---

## 9. Technical Considerations

### 9.1 Startup Performance
- The popup must appear **instantly** when a URL is clicked
- Target: < 200ms from click to popup visible
- Strategies:
  - Pre-cache browser list on first run
  - Minimal dependencies
  - Consider Native AOT for faster cold start

### 9.2 Admin Requirements
- **Registration**: Requires admin (writes to HKLM)
- **Normal usage**: No admin required
- Installer handles admin elevation

### 9.3 Uninstallation
- Remove all registry keys
- Prompt user to select a new default browser

---

## 10. Success Metrics

| Metric | Target |
|--------|--------|
| Popup appearance time | < 200ms |
| Browser launch time | < 100ms after selection |
| Memory usage | < 30 MB |
| Installer size | < 10 MB |

---

## 11. Similar Projects for Reference

- [BrowserSelect](https://github.com/zumoshi/BrowserSelect) - Open source browser selector
- [BrowserPicker](https://github.com/nicosabena/BrowserPicker) - Another browser chooser
- [Browserosaurus](https://browserosaurus.com/) - macOS equivalent

---

## 12. Next Steps

1. **Review this specification** - Confirm the approach meets your needs
2. **Switch to Code mode** - Implement the Browser Selector Proxy
3. **Test registration** - Verify Windows recognizes BeSwitch as a browser
4. **Test URL handling** - Confirm popup appears when clicking links
