using System.Text.Json;
using LinoriaLib.Core;

namespace LinoriaLib.Addons;

/// <summary>
/// Full port of the original ThemeManager.lua.
/// Handles built-in themes, custom themes, persistence and live updates.
/// </summary>
public sealed class ThemeManager
{
    public string Folder { get; private set; } = "LinoriaLibSettings";
    public Library? Library { get; private set; }
    public string? DefaultTheme { get; set; }

    public Dictionary<string, (int Order, Dictionary<string, string> Colors)> BuiltInThemes { get; } = new()
    {
        ["Default"] = (1, new()
        {
            ["FontColor"] = "ffffff",
            ["MainColor"] = "1c1c1c",
            ["AccentColor"] = "0055ff",
            ["BackgroundColor"] = "141414",
            ["OutlineColor"] = "323232"
        }),
        ["BBot"] = (2, new()
        {
            ["FontColor"] = "ffffff",
            ["MainColor"] = "1e1e1e",
            ["AccentColor"] = "7e48a3",
            ["BackgroundColor"] = "232323",
            ["OutlineColor"] = "141414"
        }),
        ["Fatality"] = (3, new()
        {
            ["FontColor"] = "ffffff",
            ["MainColor"] = "1e1842",
            ["AccentColor"] = "c50754",
            ["BackgroundColor"] = "191335",
            ["OutlineColor"] = "3c355d"
        }),
        ["Jester"] = (4, new()
        {
            ["FontColor"] = "ffffff",
            ["MainColor"] = "242424",
            ["AccentColor"] = "db4467",
            ["BackgroundColor"] = "1c1c1c",
            ["OutlineColor"] = "373737"
        }),
        ["Mint"] = (5, new()
        {
            ["FontColor"] = "ffffff",
            ["MainColor"] = "242424",
            ["AccentColor"] = "3db488",
            ["BackgroundColor"] = "1c1c1c",
            ["OutlineColor"] = "373737"
        }),
        ["Tokyo Night"] = (6, new()
        {
            ["FontColor"] = "ffffff",
            ["MainColor"] = "191925",
            ["AccentColor"] = "6759b3",
            ["BackgroundColor"] = "16161f",
            ["OutlineColor"] = "323232"
        }),
        ["Ubuntu"] = (7, new()
        {
            ["FontColor"] = "ffffff",
            ["MainColor"] = "3e3e3e",
            ["AccentColor"] = "e2581e",
            ["BackgroundColor"] = "323232",
            ["OutlineColor"] = "191919"
        }),
        ["Quartz"] = (8, new()
        {
            ["FontColor"] = "ffffff",
            ["MainColor"] = "232330",
            ["AccentColor"] = "426e87",
            ["BackgroundColor"] = "1d1b26",
            ["OutlineColor"] = "27232f"
        }),
    };

    private static readonly string[] ColorFields =
    {
        "FontColor", "MainColor", "AccentColor", "BackgroundColor", "OutlineColor"
    };

    public void SetLibrary(Library library)
    {
        Library = library;
        library.ThemeManager = this;
    }

    public void SetFolder(string folder)
    {
        Folder = folder;
        BuildFolderTree();
    }

    public void BuildFolderTree()
    {
        var paths = new List<string>();
        var parts = Folder.Split('/', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 1; i <= parts.Length; i++)
            paths.Add(string.Join("/", parts.Take(i)));

        paths.Add(Path.Combine(Folder, "themes"));
        paths.Add(Path.Combine(Folder, "settings"));

        foreach (var p in paths)
        {
            if (!Directory.Exists(p))
                Directory.CreateDirectory(p);
        }
    }

    public void ApplyTheme(string themeName)
    {
        if (Library is null) return;

        Dictionary<string, string>? scheme = null;

        if (BuiltInThemes.TryGetValue(themeName, out var builtIn))
            scheme = builtIn.Colors;
        else
            scheme = GetCustomTheme(themeName);

        if (scheme is null) return;

        foreach (var (key, hex) in scheme)
        {
            var color = Color3.FromHex(hex);
            switch (key)
            {
                case "FontColor": Library.FontColor = color; break;
                case "MainColor": Library.MainColor = color; break;
                case "AccentColor": Library.AccentColor = color; break;
                case "BackgroundColor": Library.BackgroundColor = color; break;
                case "OutlineColor": Library.OutlineColor = color; break;
            }

            if (Library.Options.TryGetValue(key, out var opt) && opt is ColorPickerOption cp)
                cp.SetValueRGB(color);
        }

        ThemeUpdate();
    }

    public void ThemeUpdate()
    {
        if (Library is null) return;

        // Pull live values from color pickers if they exist
        foreach (var field in ColorFields)
        {
            if (Library.Options.TryGetValue(field, out var opt) && opt is ColorPickerOption cp)
            {
                switch (field)
                {
                    case "FontColor": Library.FontColor = cp.Value; break;
                    case "MainColor": Library.MainColor = cp.Value; break;
                    case "AccentColor": Library.AccentColor = cp.Value; break;
                    case "BackgroundColor": Library.BackgroundColor = cp.Value; break;
                    case "OutlineColor": Library.OutlineColor = cp.Value; break;
                }
            }
        }

        Library.UpdateColorsUsingRegistry();
    }

    public void LoadDefault()
    {
        string theme = "Default";
        var defaultPath = Path.Combine(Folder, "themes", "default.txt");

        bool isDefault = true;
        if (File.Exists(defaultPath))
        {
            var content = File.ReadAllText(defaultPath).Trim();
            if (BuiltInThemes.ContainsKey(content))
                theme = content;
            else if (GetCustomTheme(content) is not null)
            {
                theme = content;
                isDefault = false;
            }
        }
        else if (!string.IsNullOrEmpty(DefaultTheme) && BuiltInThemes.ContainsKey(DefaultTheme))
        {
            theme = DefaultTheme;
        }

        if (isDefault)
        {
            if (Library?.Options.TryGetValue("ThemeManager_ThemeList", out var opt) == true &&
                opt is DropdownOption dd)
            {
                dd.SetValue(theme);
            }
            else
            {
                ApplyTheme(theme);
            }
        }
        else
        {
            ApplyTheme(theme);
        }
    }

    public void SaveDefault(string theme)
    {
        Directory.CreateDirectory(Path.Combine(Folder, "themes"));
        File.WriteAllText(Path.Combine(Folder, "themes", "default.txt"), theme);
    }

    public Dictionary<string, string>? GetCustomTheme(string file)
    {
        var path = Path.Combine(Folder, "themes", file);
        if (!file.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            path += ".json";

        if (!File.Exists(path)) return null;

        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        }
        catch
        {
            return null;
        }
    }

    public void SaveCustomTheme(string fileName)
    {
        if (Library is null) return;
        if (string.IsNullOrWhiteSpace(fileName))
        {
            Library.Notify("Invalid file name for theme (empty)", 3);
            return;
        }

        var theme = new Dictionary<string, string>();
        foreach (var field in ColorFields)
        {
            if (Library.Options.TryGetValue(field, out var opt) && opt is ColorPickerOption cp)
                theme[field] = cp.Value.ToHex().TrimStart('#');
            else
            {
                // fallback to current library colors
                theme[field] = field switch
                {
                    "FontColor" => Library.FontColor.ToHex().TrimStart('#'),
                    "MainColor" => Library.MainColor.ToHex().TrimStart('#'),
                    "AccentColor" => Library.AccentColor.ToHex().TrimStart('#'),
                    "BackgroundColor" => Library.BackgroundColor.ToHex().TrimStart('#'),
                    "OutlineColor" => Library.OutlineColor.ToHex().TrimStart('#'),
                    _ => "ffffff"
                };
            }
        }

        Directory.CreateDirectory(Path.Combine(Folder, "themes"));
        var path = Path.Combine(Folder, "themes", fileName + ".json");
        File.WriteAllText(path, JsonSerializer.Serialize(theme, new JsonSerializerOptions { WriteIndented = true }));
    }

    public List<string> ReloadCustomThemes()
    {
        var dir = Path.Combine(Folder, "themes");
        if (!Directory.Exists(dir)) return new List<string>();

        return Directory.GetFiles(dir, "*.json")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(n => n is not null)
            .Cast<string>()
            .ToList();
    }

    // ---------- UI construction helpers (mirror original) ----------

    public void ApplyToTab(UI.Tab tab)
    {
        if (Library is null) throw new InvalidOperationException("Must set ThemeManager.Library first!");
        var groupbox = tab.AddLeftGroupbox("Themes");
        CreateThemeManager(groupbox);
    }

    public void ApplyToGroupbox(UI.Groupbox groupbox)
    {
        if (Library is null) throw new InvalidOperationException("Must set ThemeManager.Library first!");
        CreateThemeManager(groupbox);
    }

    public void CreateThemeManager(UI.Groupbox groupbox)
    {
        if (Library is null) return;

        groupbox.AddLabel("Background color").AddColorPicker("BackgroundColor",
            new ColorPickerConfig { Default = Library.BackgroundColor });
        groupbox.AddLabel("Main color").AddColorPicker("MainColor",
            new ColorPickerConfig { Default = Library.MainColor });
        groupbox.AddLabel("Accent color").AddColorPicker("AccentColor",
            new ColorPickerConfig { Default = Library.AccentColor });
        groupbox.AddLabel("Outline color").AddColorPicker("OutlineColor",
            new ColorPickerConfig { Default = Library.OutlineColor });
        groupbox.AddLabel("Font color").AddColorPicker("FontColor",
            new ColorPickerConfig { Default = Library.FontColor });

        var themesArray = BuiltInThemes.OrderBy(kv => kv.Value.Order).Select(kv => kv.Key).ToList();

        groupbox.AddDivider();
        groupbox.AddDropdown("ThemeManager_ThemeList", new DropdownConfig
        {
            Text = "Theme list",
            Values = themesArray,
            Default = 1
        });

        groupbox.AddButton("Set as default", () =>
        {
            if (Library.Options.TryGetValue("ThemeManager_ThemeList", out var opt) &&
                opt is DropdownOption dd && dd.Value is string name)
            {
                SaveDefault(name);
                Library.Notify($"Set default theme to \"{name}\"");
            }
        });

        if (Library.Options.TryGetValue("ThemeManager_ThemeList", out var listOpt) &&
            listOpt is DropdownOption themeList)
        {
            themeList.OnChanged(() =>
            {
                if (themeList.Value is string name)
                    ApplyTheme(name);
            });
        }

        groupbox.AddDivider();
        groupbox.AddInput("ThemeManager_CustomThemeName", new InputConfig { Text = "Custom theme name" });
        groupbox.AddDropdown("ThemeManager_CustomThemeList", new DropdownConfig
        {
            Text = "Custom themes",
            Values = ReloadCustomThemes(),
            AllowNull = true
        });

        groupbox.AddDivider();
        groupbox.AddButton("Save theme", () =>
        {
            if (Library.Options.TryGetValue("ThemeManager_CustomThemeName", out var nameOpt) &&
                nameOpt is InputOption input)
            {
                SaveCustomTheme(input.Value);
                if (Library.Options.TryGetValue("ThemeManager_CustomThemeList", out var list) &&
                    list is DropdownOption dd)
                {
                    dd.SetValues(ReloadCustomThemes());
                    dd.SetValue(null);
                }
            }
        }).AddButton("Load theme", () =>
        {
            if (Library.Options.TryGetValue("ThemeManager_CustomThemeList", out var list) &&
                list is DropdownOption dd && dd.Value is string name)
            {
                ApplyTheme(name);
            }
        });

        groupbox.AddButton("Refresh list", () =>
        {
            if (Library.Options.TryGetValue("ThemeManager_CustomThemeList", out var list) &&
                list is DropdownOption dd)
            {
                dd.SetValues(ReloadCustomThemes());
                dd.SetValue(null);
            }
        });

        groupbox.AddButton("Set as default", () =>
        {
            if (Library.Options.TryGetValue("ThemeManager_CustomThemeList", out var list) &&
                list is DropdownOption dd && dd.Value is string name && !string.IsNullOrEmpty(name))
            {
                SaveDefault(name);
                Library.Notify($"Set default theme to \"{name}\"");
            }
        });

        LoadDefault();

        // Live update hooks
        void UpdateTheme() => ThemeUpdate();
        foreach (var field in ColorFields)
        {
            if (Library.Options.TryGetValue(field, out var opt) && opt is ColorPickerOption cp)
                cp.OnChanged(UpdateTheme);
        }
    }
}
