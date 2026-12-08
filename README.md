# LinoriaLib C# Port

Professional C# rewrite of the popular Roblox UI library **LinoriaLib** (original by violin-suzutsuki / wally).

## Structure

```
LinoriaLibCSharp/
├── src/
│   ├── LinoriaLib/           # Core library (Library.cs + supporting types)
│   ├── LinoriaLib.Addons/    # ThemeManager + SaveManager
│   └── LinoriaLib.Example/   # Usage example mirroring the original Example.lua
├── docs/
└── LinoriaLib.sln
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
