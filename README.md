# BeSwitch

## 🔀 The Smart Browser Selector for Windows 11

**Tired of Windows forcing you to use one default browser?** BeSwitch gives you the freedom to choose your browser for every link you click.

---

## The Problem

Windows 11 makes it frustratingly difficult to switch between browsers:
- 😤 Changing the default browser requires navigating through multiple settings screens
- 🔒 Microsoft actively blocks apps from programmatically changing the default
- 🚫 You're forced to pick ONE browser for ALL links

**But what if you want:**
- 🏢 Chrome for work (G Suite, company apps)
- 🦊 Firefox for personal browsing (privacy-focused)
- 🌊 Edge for Microsoft 365 and Bing AI
- 🔒 Brave for crypto and privacy-sensitive sites

---

## The Solution: BeSwitch

BeSwitch is a **browser selector** that intercepts every link you click and lets you choose which browser opens it. Think of it as a **smart traffic controller** for your web links.

### How It Works

1. **Install BeSwitch** and set it as your "default browser"
2. **Click any link** anywhere in Windows (email, documents, chat apps)
3. **A sleek popup appears** showing all your installed browsers
4. **Pick your browser** with a click or keyboard shortcut (1-9)
5. **Done!** The link opens in your chosen browser

```
📧 Email Link Clicked → 🔀 BeSwitch → 🦊 Firefox (your choice)
📄 PDF Link Clicked   → 🔀 BeSwitch → 🌐 Chrome (your choice)  
💬 Teams Link Clicked → 🔀 BeSwitch → 🌊 Edge (your choice)
```

---

## ✨ Key Features

| Feature | Description |
|---------|-------------|
| **⚡ Instant Popup** | Appears in milliseconds when you click a link |
| **⌨️ Keyboard Shortcuts** | Press 1-9 to quickly select a browser |
| **🎨 Modern UI** | Native Windows 11 design with dark mode support |
| **🔍 Auto-Detection** | Finds all installed browsers automatically |
| **🚀 Lightweight** | Single executable, no background services |
| **🔓 No Hacks** | Works with Windows, not against it |

---

## 🎯 Perfect For

- **Developers** juggling multiple browser DevTools
- **Remote Workers** separating work and personal browsing
- **Privacy Enthusiasts** using different browsers for different purposes
- **Power Users** who want full control over their browsing experience
- **Anyone frustrated** with Windows 11's browser restrictions

---

## 💡 Use Cases

### Work/Life Balance
> "I use Chrome for work with all my company extensions, but Firefox for personal browsing. BeSwitch lets me choose instantly without switching defaults."

### Privacy-Conscious Browsing
> "Banking links open in my hardened Firefox, while regular browsing goes to Chrome. Different browsers for different trust levels."

### Developer Workflow
> "Testing a site? I can open the same link in Chrome, Firefox, and Edge with just three clicks. No more copy-pasting URLs."

### Multiple Accounts
> "I have personal and work Google accounts. Chrome for work, Firefox for personal. BeSwitch keeps them separate effortlessly."

---

## 🚀 Quick Start

1. **Download** `BeSwitch-Setup.exe`
2. **Install** (requires admin for browser registration)
3. **Select BeSwitch** as your default browser in Windows Settings
4. **Click any link** and enjoy the freedom to choose!

---

## 🛠️ Technical Details

- **Platform:** Windows 10/11
- **Framework:** .NET 8 (self-contained, no runtime needed)
- **Size:** ~60 MB (single executable)
- **Requirements:** None (all dependencies included)

---

## 📦 Building from Source

```powershell
# Clone the repository
git clone https://github.com/user/BeSwitch.git
cd BeSwitch

# Build the application
dotnet publish src/BeSwitch/BeSwitch.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish

# Run the application
./publish/BeSwitch.exe
```

---

## 📜 Why "BeSwitch"?

**Be** the one who decides. **Switch** between browsers freely.

*Take back control of your browsing experience.*

---

## License

MIT License - Free to use, modify, and distribute.

---

<p align="center">
  <b>BeSwitch</b> - Because you shouldn't have to choose just one browser.
</p>
