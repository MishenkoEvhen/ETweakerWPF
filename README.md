<div align="center">

# ⚡ System Tweaker Pro

**A modern, lightweight Windows 11/10 system tweaker built with C# and WPF on .NET 11.**

[![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![WPF](https://img.shields.io/badge/UI-WPF-0078D4?style=flat-square&logo=windows)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6?style=flat-square&logo=windows11)](https://www.microsoft.com/windows)
[![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)](LICENSE)

*Clean dark UI • Async execution • Multi-language • Saved user preferences*

</div>

---

## ✨ Features

- **⚡ Quick Windows Setup**
  - Show file extensions in File Explorer
  - Open *This PC* instead of *Home* by default
  - Remove the `"- Shortcut"` suffix from new shortcuts
  - Fix duplicate removable drives in the navigation pane
  - Pause the Windows Update service (`wuauserv`)
  - Hide *Task View* and *Widgets* buttons from the Windows 11 taskbar
  - Disable Sticky Keys popup
  - Disable Bing web search in the Start Menu
  - Remove Start Menu and taskbar ads / suggestions
  - Set `Chkdsk` boot timeout to 60 seconds
  - Enable Clipboard History (`Win + V`)
- **🗑️ UWP Bloatware Removal** — selectively detect and uninstall built-in apps via PowerShell (`Bing News`, `Bing Weather`, `Cortana`, `Clipchamp`, `Get Help`, `Microsoft Tips`, `Solitaire Collection`, `Feedback Hub`, `Xbox App`, `Your Phone`).
- **🌍 Multi-Language Support** — switch between **English**, **Українська**, and **Русский** instantly at runtime without restarting.
- **💾 Persistent Settings** — automatically saves your selected language and toggle states to `%AppData%\ETweakerWPF\settings.json`.
- **🛡️ Admin Rights Verification** — checks elevation status and prevents accidental failures when running without administrator privileges.
- **🎨 Modern Dark Theme** — custom toggle switches, dark dropdowns, smooth progress bar, and non-blocking async execution.

---

## 📸 Preview

> *Add a screenshot of `MainWindow` here (e.g., `docs/preview.png`)*
> ```markdown
> ![System Tweaker Pro Screenshot](docs/preview.png)
> ```

---

## 🏗️ Architecture

The project follows a clean, modular OOP design so UI and system logic stay completely separated:

```text
ETweakerWPF/
├── Core/        # Interfaces, abstract base classes (ITweak, TweakBase, TweakCategory)
├── Services/    # OS interaction, UWP management, localization & settings persistence
├── Tweaks/      # Polymorphic tweak implementations (Delegate, Registry, UWP, Services)
└── MainWindow   # WPF desktop UI with data binding & INotifyPropertyChanged
