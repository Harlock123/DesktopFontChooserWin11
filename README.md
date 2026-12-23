# DesktopFontChooserWin11

<img src="DesktopFontChooserWin11/Assets/AppIcon.png" alt="" width="96" align="right">

A tool that, run as Administrator, replaces the hard-to-read default desktop font (Segoe UI) on Windows 11 with
a font you choose.

## Install

Windows 11 only. Download the zip for your PC from the
[latest release](https://github.com/Harlock123/DesktopFontChooserWin11/releases/latest)
(`win-x64` for most PCs, `win-arm64` for ARM, `win-x86` for 32-bit Windows), unzip it, and run
`DesktopFontChooserWin11.exe`. It is one self-contained program: there is no .NET to install.

Windows SmartScreen may warn that the program is unrecognised (it is not code-signed): choose
**More info › Run anyway**.

## Use

1. Right-click `DesktopFontChooserWin11.exe` and choose **Run as administrator**. (It warns you if you didn't;
   it needs Administrator to change the system font.)
2. **Select Font** and pick a font; the sample shows how it looks.
3. **Apply Selection**, then sign out and back in to see the new font.

This changes system settings and has no undo: try it on a machine you can restore. To go back, the `Segoe UI`
entries under `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts` must be restored by hand.

`DesktopFontChooserWin11.exe --version` (or `-v`) prints the version and exits without opening a window.

## Build

```bash
dotnet build DesktopFontChooserWin11.sln -p:EnableWindowsTargeting=true   # builds on Linux/macOS too
```

Every push is built by GitHub Actions; pushes to `master` refresh the
[latest build](https://github.com/Harlock123/DesktopFontChooserWin11/releases/tag/latest), and a `v*` tag makes a
release.
