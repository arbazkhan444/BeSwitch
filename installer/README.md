# BeSwitch Installer Guide

## Building the Installer

### Option 1: Using Inno Setup (Recommended)

1. **Download and Install Inno Setup**
   - Download from: https://jrsoftware.org/isdl.php
   - Install with default options

2. **Build the Application**
   ```powershell
   dotnet publish src/BeSwitch/BeSwitch.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
   ```

3. **Compile the Installer**
   - Open `installer/BeSwitch.iss` in Inno Setup Compiler
   - Click "Build" → "Compile"
   - The setup file will be created in `installer/output/BeSwitch-Setup-1.0.0.exe`

### Option 2: Manual Installation (No Installer)

1. **Build the Application**
   ```powershell
   dotnet publish src/BeSwitch/BeSwitch.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
   ```

2. **Copy Files**
   - Copy all files from `publish/` folder to your desired location (e.g., `C:\Program Files\BeSwitch\`)

3. **Register as Browser (Run as Administrator)**
   ```powershell
   # Run this from the installation folder
   .\BeSwitch.exe --register
   ```

4. **Set as Default Browser**
   - Open Windows Settings → Default Apps
   - Click on "Web browser"
   - Select "BeSwitch"

---

## What the Installer Does

1. **Copies Files** - Installs BeSwitch.exe to Program Files
2. **Creates Registry Keys** - Registers BeSwitch as a browser:
   - `HKLM\SOFTWARE\Clients\StartMenuInternet\BeSwitch`
   - `HKCR\BeSwitch.Url`
   - `HKLM\SOFTWARE\RegisteredApplications`
3. **Creates Shortcuts** - Start Menu and optional Desktop icon
4. **Opens Settings** - Prompts user to set BeSwitch as default browser

---

## Uninstallation

- Use Windows "Add or Remove Programs"
- Or run the uninstaller from Start Menu

This will:
- Remove all files
- Clean up registry entries
- BeSwitch will no longer appear as a browser option

---

## Troubleshooting

### BeSwitch doesn't appear in browser list
- Ensure installer ran with admin privileges
- Try running `BeSwitch.exe --register` as administrator

### Links don't open BeSwitch popup
- Verify BeSwitch is set as default in Settings → Default Apps → Web Browser
- Try clicking a link in Notepad or another non-browser application

### Popup appears but browsers are missing
- Some browsers may not register properly in Windows
- Check that browsers appear in `HKLM\SOFTWARE\Clients\StartMenuInternet`
