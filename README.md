# PerfectBat

> A visual batch script builder for Windows optimization — no coding required.

> ⚠️ **Work in progress** — This project is far from finished. Many features are incomplete, placeholder code is present, and the overall functionality is still under active development. Do not use in production.

## What it does

PerfectBat is a Windows desktop application built with VB.NET that lets you generate custom `.bat` scripts through a clean dark-themed UI. You configure your script's parameters visually, then export it as a ready-to-run batch file.

### Features

- **Custom script identity** — Set the window title, color theme, and menu prompt text
- **Network optimization** — Optionally inject TCP tuning commands via `netsh` (RSS, CTCP, FastOpen, ECN, timestamps, etc.)
- **Temp file cleanup** — Optionally include commands to wipe Windows temp folders, prefetch cache, cookies, and browser history
- **Menu system** — Configure 1 or 2 menu options with navigation via `goto` labels
- **Live preview** — Generated script is displayed in a richtext box before export
- **Save to file** — Export your `.bat` script anywhere on disk via a save dialog

## Built with

- VB.NET (.NET Framework)
- [Bunifu UI v1.5.3](https://bunifuframework.com/) — custom UI components
- [MaterialSkin](https://github.com/IgnaceMaes/MaterialSkin) — Material Design theme (dark mode)
- Visual Studio 2019

## Getting started

### Requirements

- Windows 10 or later
- .NET Framework 4.x

### Run

1. Open `PerfectBat.sln` in Visual Studio
2. Build the solution (`Ctrl+Shift+B`)
3. Run the executable from `bin/Debug/PerfectBat.exe`

> **Note:** The generated `.bat` scripts that apply network settings require running as Administrator.

## Project structure

```
PerfectBat/
├── Form1.vb              # Main UI logic and script generation
├── Form1.Designer.vb     # Auto-generated UI layout
├── Class1.vb             # Custom UI controls (buttons, textboxes, toggles, etc.)
├── Resources/
│   └── recycle.png
└── PerfectBat.vbproj
```

## Usage

1. Fill in the script title, color, and menu prompt
2. Set the number of menu options (1 or 2)
3. Check the optimizations you want to include:
   - ☑ Network optimization (TCP tweaks)
   - ☑ Temp file cleanup
4. Click **Generate** to preview the script
5. Click **Save** to export it as a `.bat` file

## License

This project does not currently include a license file.
