# LinoriaLib C# Port

Professional C# rewrite of the popular Roblox UI library **LinoriaLib** (original by violin-suzutsuki / wally).

## Structure

```
LinoriaLibCSharp/
├── LinoriaLib.sln                          # Solution file
├── README.md
├── docs/
│   └── PORTING_NOTES.md
└── src/
    ├── LinoriaLib/                         # Core library
    │   ├── LinoriaLib.csproj
    │   ├── Library.cs
    │   ├── Core/
    │   │   ├── Colors.cs
    │   │   └── Options.cs
    │   └── UI/
    │       └── Window.cs
    │
    ├── LinoriaLib.Addons/                  # ThemeManager + SaveManager
    │   ├── LinoriaLib.Addons.csproj
    │   ├── ThemeManager.cs
    │   └── SaveManager.cs
    │
    └── LinoriaLib.Example/                 # Demo / usage example
        ├── LinoriaLib.Example.csproj
        └── Program.cs
```

## How to Build & Run
1. Restore + Build the entire solution
From the repository root (LinoriaLibCSharp/):

```bash
dotnet restore
dotnet build
```
or
```bash
dotnet build LinoriaLib.sln
```
Then run:
```bash
dotnet run --project src/LinoriaLib.Example/LinoriaLib.Example.csproj
```

## Design Notes

- Public API deliberately kept as close as possible to the Lua original so existing knowledge transfers.
- Roblox-specific services (UserInputService, TweenService, CoreGui, Drawing, etc.) are abstracted behind interfaces so the library can be used with:
  - External overlays (ImGui, DirectX, etc.)
  - WPF / Avalonia desktop UIs
  - Unity / Godot
  - Pure headless config systems
- ThemeManager and SaveManager are fully ported and functional.
- Color, Toggle, Slider, Dropdown, KeyPicker, ColorPicker, DependencyBox, etc. have complete state + event models.
- The heavy GUI construction code from the original Library.lua is intentionally not duplicated 1:1; instead you get a clean, typed object model that a renderer can consume.

## Quick Start

See `src/LinoriaLib.Example/Program.cs`.
