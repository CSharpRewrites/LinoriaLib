namespace LinoriaLib.Core;

public abstract class BaseOption
{
    public string Index { get; }
    public string Type { get; protected set; } = "Unknown";
    public string Text { get; set; } = "";
    public string? Tooltip { get; set; }

    protected BaseOption(string index) => Index = index;

    public event Action? Changed;

    protected void RaiseChanged() => Changed?.Invoke();
}

public sealed class ToggleOption : BaseOption
{
    private bool _value;

    public bool Value
    {
        get => _value;
        private set
        {
            if (_value == value) return;
            _value = value;
            RaiseChanged();
            Callback?.Invoke(_value);
        }
    }

    public Action<bool>? Callback { get; set; }

    public ToggleOption(string index, bool defaultValue = false) : base(index)
    {
        Type = "Toggle";
        _value = defaultValue;
    }

    public void SetValue(bool value) => Value = value;
    public void OnChanged(Action callback) => Changed += callback;
    public void OnChanged(Action<bool> callback) => Changed += () => callback(Value);
}

public sealed class SliderOption : BaseOption
{
    private double _value;

    public double Value
    {
        get => _value;
        private set
        {
            var clamped = Math.Clamp(value, Min, Max);
            if (Math.Abs(_value - clamped) < 1e-9) return;
            _value = clamped;
            RaiseChanged();
            Callback?.Invoke(_value);
        }
    }

    public double Min { get; }
    public double Max { get; }
    public int Rounding { get; }
    public string? Suffix { get; set; }
    public bool Compact { get; set; }
    public bool HideMax { get; set; }
    public Action<double>? Callback { get; set; }

    public SliderOption(string index, double defaultValue, double min, double max, int rounding = 0)
        : base(index)
    {
        Type = "Slider";
        Min = min;
        Max = max;
        Rounding = rounding;
        _value = Math.Clamp(defaultValue, min, max);
    }

    public void SetValue(double value) => Value = value;
    public void SetValue(string value)
    {
        if (double.TryParse(value, out var d)) SetValue(d);
    }

    public void OnChanged(Action callback) => Changed += callback;
    public void OnChanged(Action<double> callback) => Changed += () => callback(Value);
}

public sealed class DropdownOption : BaseOption
{
    private object? _value; // string for single, Dictionary<string,bool> for multi

    public object? Value
    {
        get => _value;
        private set
        {
            _value = value;
            RaiseChanged();
            Callback?.Invoke(_value);
        }
    }

    public List<string> Values { get; private set; } = new();
    public bool Multi { get; }
    public string? SpecialType { get; set; } // "Player", "Team"
    public bool AllowNull { get; set; }
    public Action<object?>? Callback { get; set; }

    public DropdownOption(string index, IEnumerable<string> values, object? defaultValue = null, bool multi = false)
        : base(index)
    {
        Type = "Dropdown";
        Multi = multi;
        Values = values.ToList();

        if (multi)
        {
            var dict = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (var v in Values) dict[v] = false;

            if (defaultValue is Dictionary<string, bool> d)
            {
                foreach (var kv in d) if (dict.ContainsKey(kv.Key)) dict[kv.Key] = kv.Value;
            }
            else if (defaultValue is string s && dict.ContainsKey(s))
                dict[s] = true;
            else if (defaultValue is int i && i >= 1 && i <= Values.Count)
                dict[Values[i - 1]] = true;

            _value = dict;
        }
        else
        {
            if (defaultValue is string s && Values.Contains(s))
                _value = s;
            else if (defaultValue is int i && i >= 1 && i <= Values.Count)
                _value = Values[i - 1];
            else if (Values.Count > 0)
                _value = Values[0];
        }
    }

    public void SetValues(IEnumerable<string> newValues)
    {
        Values = newValues.ToList();
        // Keep current selection if still valid
    }

    public void SetValue(object? value)
    {
        if (Multi)
        {
            if (value is Dictionary<string, bool> d)
                Value = d;
            else if (value is IEnumerable<string> list)
            {
                var dict = Values.ToDictionary(v => v, v => list.Contains(v), StringComparer.OrdinalIgnoreCase);
                Value = dict;
            }
        }
        else
        {
            if (value is string s)
                Value = s;
            else if (value is int i && i >= 1 && i <= Values.Count)
                Value = Values[i - 1];
        }
    }

    public void OnChanged(Action callback) => Changed += callback;
    public void OnChanged(Action<object?> callback) => Changed += () => callback(Value);
}

public sealed class InputOption : BaseOption
{
    private string _value = "";

    public string Value
    {
        get => _value;
        private set
        {
            if (_value == value) return;
            _value = value ?? "";
            RaiseChanged();
            Callback?.Invoke(_value);
        }
    }

    public bool Numeric { get; set; }
    public bool Finished { get; set; } // only fire on enter
    public string? Placeholder { get; set; }
    public int? MaxLength { get; set; }
    public Action<string>? Callback { get; set; }

    public InputOption(string index, string defaultValue = "") : base(index)
    {
        Type = "Input";
        _value = defaultValue ?? "";
    }

    public void SetValue(string value) => Value = value;
    public void OnChanged(Action callback) => Changed += callback;
    public void OnChanged(Action<string> callback) => Changed += () => callback(Value);
}

public sealed class ColorPickerOption : BaseOption
{
    private Color3 _value;
    private float _transparency;

    public Color3 Value
    {
        get => _value;
        private set
        {
            if (_value.Equals(value)) return;
            _value = value;
            RaiseChanged();
            Callback?.Invoke(_value);
        }
    }

    public float Transparency
    {
        get => _transparency;
        private set
        {
            var clamped = Math.Clamp(value, 0f, 1f);
            if (Math.Abs(_transparency - clamped) < 1e-5) return;
            _transparency = clamped;
            RaiseChanged();
        }
    }

    public string Title { get; set; } = "Color picker";
    public Action<Color3>? Callback { get; set; }

    public ColorPickerOption(string index, Color3 defaultColor, float transparency = 0f) : base(index)
    {
        Type = "ColorPicker";
        _value = defaultColor;
        _transparency = transparency;
    }

    public void SetValueRGB(Color3 color, float? transparency = null)
    {
        Value = color;
        if (transparency.HasValue) Transparency = transparency.Value;
    }

    public void SetValue(Color3 color) => Value = color;

    public void OnChanged(Action callback) => Changed += callback;
    public void OnChanged(Action<Color3> callback) => Changed += () => callback(Value);
}

public sealed class KeyPickerOption : BaseOption
{
    private string _value = "None";
    private string _mode = "Toggle"; // Always, Toggle, Hold

    public string Value
    {
        get => _value;
        private set
        {
            if (_value == value) return;
            _value = value;
            RaiseChanged();
            ChangedCallback?.Invoke(value);
        }
    }

    public string Mode
    {
        get => _mode;
        private set
        {
            if (_mode == value) return;
            _mode = value;
            RaiseChanged();
        }
    }

    public bool SyncToggleState { get; set; }
    public bool NoUI { get; set; }
    public Action<bool>? Callback { get; set; }       // when activated
    public Action<string>? ChangedCallback { get; set; } // when key/mode changes

    private bool _state;

    public KeyPickerOption(string index, string defaultKey = "None", string mode = "Toggle") : base(index)
    {
        Type = "KeyPicker";
        _value = defaultKey;
        _mode = mode;
    }

    public void SetValue(string key, string mode)
    {
        Value = key;
        Mode = mode;
    }

    public void SetValue((string key, string mode) tuple) => SetValue(tuple.key, tuple.mode);

    public bool GetState() => _state;

    public void SetState(bool state)
    {
        _state = state;
        Callback?.Invoke(state);
    }

    public void OnClick(Action callback) => Callback += _ => callback();
    public void OnClick(Action<bool> callback) => Callback += callback;
    public void OnChanged(Action callback) => Changed += callback;
    public void OnChanged(Action<string> callback) => Changed += () => callback(Value);
}
