using LinoriaLib.Core;

namespace LinoriaLib;

/// <summary>
/// Core library entry point. Mirrors the original Lua Library table.
/// </summary>
public sealed class Library
{
    public static Library Instance { get; private set; } = new();

    // Global registries (mirroring getgenv().Toggles / Options)
    public Dictionary<string, ToggleOption> Toggles { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, BaseOption> Options { get; } = new(StringComparer.OrdinalIgnoreCase);

    // Theme colors
    public Color3 FontColor { get; set; } = Color3.FromRGB(255, 255, 255);
    public Color3 MainColor { get; set; } = Color3.FromRGB(28, 28, 28);
    public Color3 BackgroundColor { get; set; } = Color3.FromRGB(20, 20, 20);
    public Color3 AccentColor { get; set; } = Color3.FromRGB(0, 85, 255);
    public Color3 OutlineColor { get; set; } = Color3.FromRGB(50, 50, 50);
    public Color3 RiskColor { get; set; } = Color3.FromRGB(255, 50, 50);
    public Color3 Black { get; } = Color3.Black;

    public Color3 AccentColorDark => AccentColor.Darker();

    public Color3? ColorClipboard { get; set; }
    public Color3 CurrentRainbowColor { get; private set; } = Color3.FromHSV(0, 0.8f, 1);
    public float CurrentRainbowHue { get; private set; }

    public bool NotifyOnError { get; set; } = true;
    public bool Unloaded { get; private set; }
    public Action? OnUnloadCallback { get; set; }

    public KeyPickerOption? ToggleKeybind { get; set; }

    // Managers (set by addons)
    public object? ThemeManager { get; set; }
    public object? SaveManager { get; set; }

    // Simple event system for external renderers / input
    public event Action<string>? NotificationRequested;
    public event Action? ColorsUpdated;
    public event Action? UnloadedEvent;

    private readonly List<IDisposable> _signals = new();
    private float _rainbowStep;
    private float _hue;

    public Library()
    {
        Instance = this;
        // Rainbow loop would be driven by the host's render tick
    }

    public void TickRainbow(float delta)
    {
        _rainbowStep += delta;
        if (_rainbowStep >= 1f / 60f)
        {
            _rainbowStep = 0;
            _hue += 1f / 400f;
            if (_hue > 1f) _hue = 0;
            CurrentRainbowHue = _hue;
            CurrentRainbowColor = Color3.FromHSV(_hue, 0.8f, 1f);
        }
    }

    public void SafeCallback(Action? action)
    {
        if (action is null) return;
        if (!NotifyOnError)
        {
            action();
            return;
        }

        try { action(); }
        catch (Exception ex)
        {
            Notify(ex.Message, 3);
        }
    }

    public void SafeCallback<T>(Action<T>? action, T arg)
    {
        if (action is null) return;
        if (!NotifyOnError)
        {
            action(arg);
            return;
        }

        try { action(arg); }
        catch (Exception ex)
        {
            Notify(ex.Message, 3);
        }
    }

    public void Notify(string text, double time = 5.0)
    {
        NotificationRequested?.Invoke(text);
        // Host is responsible for actually displaying the toast
    }

    public void AttemptSave()
    {
        // SaveManager will hook this if present
    }

    public void UpdateColorsUsingRegistry()
    {
        ColorsUpdated?.Invoke();
    }

    public void OnUnload(Action callback) => OnUnloadCallback = callback;

    public void Unload()
    {
        foreach (var s in _signals) s.Dispose();
        _signals.Clear();
        OnUnloadCallback?.Invoke();
        Unloaded = true;
        UnloadedEvent?.Invoke();
    }

    public void GiveSignal(IDisposable signal) => _signals.Add(signal);

    // ---------- Window / Tab / Groupbox factory ----------

    public Window CreateWindow(WindowConfig config)
    {
        return new Window(this, config);
    }

    public Window CreateWindow(string title, bool autoShow = false)
    {
        return CreateWindow(new WindowConfig
        {
            Title = title,
            AutoShow = autoShow
        });
    }

    // ---------- Helper factories used by Groupboxes ----------

    public ToggleOption CreateToggle(string index, ToggleConfig cfg)
    {
        var t = new ToggleOption(index, cfg.Default)
        {
            Text = cfg.Text ?? index,
            Tooltip = cfg.Tooltip,
            Callback = cfg.Callback
        };
        Toggles[index] = t;
        return t;
    }

    public SliderOption CreateSlider(string index, SliderConfig cfg)
    {
        var s = new SliderOption(index, cfg.Default, cfg.Min, cfg.Max, cfg.Rounding)
        {
            Text = cfg.Text ?? index,
            Suffix = cfg.Suffix,
            Compact = cfg.Compact,
            HideMax = cfg.HideMax,
            Callback = cfg.Callback
        };
        Options[index] = s;
        return s;
    }

    public DropdownOption CreateDropdown(string index, DropdownConfig cfg)
    {
        var d = new DropdownOption(index, cfg.Values ?? new List<string>(), cfg.Default, cfg.Multi)
        {
            Text = cfg.Text ?? index,
            Tooltip = cfg.Tooltip,
            SpecialType = cfg.SpecialType,
            AllowNull = cfg.AllowNull,
            Callback = cfg.Callback
        };
        Options[index] = d;
        return d;
    }

    public InputOption CreateInput(string index, InputConfig cfg)
    {
        var i = new InputOption(index, cfg.Default ?? "")
        {
            Text = cfg.Text ?? index,
            Tooltip = cfg.Tooltip,
            Numeric = cfg.Numeric,
            Finished = cfg.Finished,
            Placeholder = cfg.Placeholder,
            MaxLength = cfg.MaxLength,
            Callback = cfg.Callback
        };
        Options[index] = i;
        return i;
    }

    public ColorPickerOption CreateColorPicker(string index, ColorPickerConfig cfg)
    {
        var c = new ColorPickerOption(index, cfg.Default, cfg.Transparency)
        {
            Text = cfg.Title ?? "Color",
            Title = cfg.Title ?? "Color picker",
            Callback = cfg.Callback
        };
        Options[index] = c;
        return c;
    }

    public KeyPickerOption CreateKeyPicker(string index, KeyPickerConfig cfg)
    {
        var k = new KeyPickerOption(index, cfg.Default ?? "None", cfg.Mode ?? "Toggle")
        {
            Text = cfg.Text ?? index,
            SyncToggleState = cfg.SyncToggleState,
            NoUI = cfg.NoUI,
            Callback = cfg.Callback,
            ChangedCallback = cfg.ChangedCallback
        };
        Options[index] = k;
        return k;
    }

    public void SetWatermarkVisibility(bool visible) { /* host handles */ }
    public void SetWatermark(string text) { /* host handles */ }
}

// ---------- Config records ----------

public sealed class WindowConfig
{
    public string Title { get; set; } = "Window";
    public bool Center { get; set; }
    public bool AutoShow { get; set; }
    public int TabPadding { get; set; } = 0;
    public double MenuFadeTime { get; set; } = 0.2;
    // Position / Size left for the renderer
}

public sealed class ToggleConfig
{
    public string? Text { get; set; }
    public bool Default { get; set; }
    public string? Tooltip { get; set; }
    public Action<bool>? Callback { get; set; }
}

public sealed class SliderConfig
{
    public string? Text { get; set; }
    public double Default { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
    public int Rounding { get; set; }
    public string? Suffix { get; set; }
    public bool Compact { get; set; }
    public bool HideMax { get; set; }
    public Action<double>? Callback { get; set; }
}

public sealed class DropdownConfig
{
    public string? Text { get; set; }
    public List<string>? Values { get; set; }
    public object? Default { get; set; }
    public bool Multi { get; set; }
    public string? SpecialType { get; set; }
    public bool AllowNull { get; set; }
    public string? Tooltip { get; set; }
    public Action<object?>? Callback { get; set; }
}

public sealed class InputConfig
{
    public string? Text { get; set; }
    public string? Default { get; set; }
    public bool Numeric { get; set; }
    public bool Finished { get; set; }
    public string? Tooltip { get; set; }
    public string? Placeholder { get; set; }
    public int? MaxLength { get; set; }
    public Action<string>? Callback { get; set; }
}

public sealed class ColorPickerConfig
{
    public Color3 Default { get; set; } = Color3.White;
    public string? Title { get; set; }
    public float Transparency { get; set; }
    public Action<Color3>? Callback { get; set; }
}

public sealed class KeyPickerConfig
{
    public string? Default { get; set; }
    public string? Mode { get; set; } = "Toggle";
    public string? Text { get; set; }
    public bool SyncToggleState { get; set; }
    public bool NoUI { get; set; }
    public Action<bool>? Callback { get; set; }
    public Action<string>? ChangedCallback { get; set; }
}
