using LinoriaLib.Core;

namespace LinoriaLib.UI;

public sealed class Window
{
    private readonly Library _lib;
    public string Title { get; private set; }
    public Dictionary<string, Tab> Tabs { get; } = new(StringComparer.OrdinalIgnoreCase);
    public bool Visible { get; private set; }

    public Window(Library lib, WindowConfig config)
    {
        _lib = lib;
        Title = config.Title;
        if (config.AutoShow) Show();
    }

    public void SetWindowTitle(string title) => Title = title;

    public Tab AddTab(string name)
    {
        var tab = new Tab(_lib, this, name);
        Tabs[name] = tab;
        if (Tabs.Count == 1) tab.Show();
        return tab;
    }

    public void Show() => Visible = true;
    public void Hide() => Visible = false;
    public void Toggle() => Visible = !Visible;
}

public sealed class Tab
{
    private readonly Library _lib;
    private readonly Window _window;
    public string Name { get; }
    public Dictionary<string, Groupbox> Groupboxes { get; } = new();
    public Dictionary<string, Tabbox> Tabboxes { get; } = new();
    public bool Visible { get; private set; }

    public Tab(Library lib, Window window, string name)
    {
        _lib = lib;
        _window = window;
        Name = name;
    }

    public void Show()
    {
        foreach (var t in _window.Tabs.Values) t.Hide();
        Visible = true;
    }

    public void Hide() => Visible = false;

    public Groupbox AddGroupbox(string name, int side = 1)
    {
        var gb = new Groupbox(_lib, name, side);
        Groupboxes[name] = gb;
        return gb;
    }

    public Groupbox AddLeftGroupbox(string name) => AddGroupbox(name, 1);
    public Groupbox AddRightGroupbox(string name) => AddGroupbox(name, 2);

    public Tabbox AddTabbox(string name = "", int side = 1)
    {
        var tb = new Tabbox(_lib, name, side);
        Tabboxes[name] = tb;
        return tb;
    }

    public Tabbox AddLeftTabbox(string name = "") => AddTabbox(name, 1);
    public Tabbox AddRightTabbox(string name = "") => AddTabbox(name, 2);
}

public class Groupbox
{
    protected readonly Library Lib;
    public string Name { get; }
    public int Side { get; }
    public List<object> Elements { get; } = new();

    public Groupbox(Library lib, string name, int side = 1)
    {
        Lib = lib;
        Name = name;
        Side = side;
    }

    public ToggleOption AddToggle(string index, ToggleConfig cfg)
    {
        var t = Lib.CreateToggle(index, cfg);
        Elements.Add(t);
        return t;
    }

    public ToggleOption AddToggle(string index, string text, bool defaultValue = false, Action<bool>? callback = null)
        => AddToggle(index, new ToggleConfig { Text = text, Default = defaultValue, Callback = callback });

    public SliderOption AddSlider(string index, SliderConfig cfg)
    {
        var s = Lib.CreateSlider(index, cfg);
        Elements.Add(s);
        return s;
    }

    public DropdownOption AddDropdown(string index, DropdownConfig cfg)
    {
        var d = Lib.CreateDropdown(index, cfg);
        Elements.Add(d);
        return d;
    }

    public InputOption AddInput(string index, InputConfig cfg)
    {
        var i = Lib.CreateInput(index, cfg);
        Elements.Add(i);
        return i;
    }

    public void AddLabel(string text, bool wrap = false)
    {
        Elements.Add(new LabelElement(text, wrap));
    }

    public void AddDivider()
    {
        Elements.Add(new DividerElement());
    }

    public ButtonElement AddButton(string text, Action? func = null, bool doubleClick = false, string? tooltip = null)
    {
        var btn = new ButtonElement(text, func, doubleClick, tooltip);
        Elements.Add(btn);
        return btn;
    }

    public ButtonElement AddButton(ButtonConfig cfg)
    {
        return AddButton(cfg.Text ?? "Button", cfg.Func, cfg.DoubleClick, cfg.Tooltip);
    }

    public ColorPickerOption AddColorPicker(string index, ColorPickerConfig cfg)
    {
        var c = Lib.CreateColorPicker(index, cfg);
        Elements.Add(c);
        return c;
    }

    public KeyPickerOption AddKeyPicker(string index, KeyPickerConfig cfg)
    {
        var k = Lib.CreateKeyPicker(index, cfg);
        Elements.Add(k);
        return k;
    }

    // Convenience: Label that can receive a ColorPicker / KeyPicker
    public LabelElement AddLabelWithPicker(string text)
    {
        var label = new LabelElement(text, false);
        Elements.Add(label);
        return label;
    }

    public DependencyBox AddDependencyBox()
    {
        var box = new DependencyBox(Lib);
        Elements.Add(box);
        return box;
    }

    public void AddBlank(int size = 3) { /* spacing element for layout */ }
}

public sealed class Tabbox
{
    private readonly Library _lib;
    public string Name { get; }
    public int Side { get; }
    public Dictionary<string, Groupbox> Tabs { get; } = new();

    public Tabbox(Library lib, string name, int side)
    {
        _lib = lib;
        Name = name;
        Side = side;
    }

    public Groupbox AddTab(string name)
    {
        var tab = new Groupbox(_lib, name);
        Tabs[name] = tab;
        return tab;
    }
}

public sealed class DependencyBox : Groupbox
{
    private readonly List<(ToggleOption toggle, bool requiredState)> _deps = new();

    public DependencyBox(Library lib) : base(lib, "DependencyBox") { }

    public void SetupDependencies(params (ToggleOption toggle, bool required)[] deps)
    {
        _deps.Clear();
        _deps.AddRange(deps);
    }

    public bool IsVisible()
    {
        foreach (var (toggle, required) in _deps)
        {
            if (toggle.Value != required) return false;
        }
        return true;
    }
}

// Simple UI element placeholders
public sealed class LabelElement
{
    public string Text { get; }
    public bool Wrap { get; }
    public LabelElement(string text, bool wrap) { Text = text; Wrap = wrap; }

    public ColorPickerOption AddColorPicker(string index, ColorPickerConfig cfg)
    {
        // In a real renderer the picker is attached to the label
        return Library.Instance.CreateColorPicker(index, cfg);
    }

    public KeyPickerOption AddKeyPicker(string index, KeyPickerConfig cfg)
    {
        return Library.Instance.CreateKeyPicker(index, cfg);
    }
}

public sealed class DividerElement { }

public sealed class ButtonElement
{
    public string Text { get; }
    public Action? Func { get; }
    public bool DoubleClick { get; }
    public string? Tooltip { get; }
    public List<ButtonElement> SubButtons { get; } = new();

    public ButtonElement(string text, Action? func, bool doubleClick, string? tooltip)
    {
        Text = text;
        Func = func;
        DoubleClick = doubleClick;
        Tooltip = tooltip;
    }

    public ButtonElement AddButton(string text, Action? func = null, bool doubleClick = false, string? tooltip = null)
    {
        var sub = new ButtonElement(text, func, doubleClick, tooltip);
        SubButtons.Add(sub);
        return sub;
    }

    public ButtonElement AddButton(ButtonConfig cfg) =>
        AddButton(cfg.Text ?? "Button", cfg.Func, cfg.DoubleClick, cfg.Tooltip);
}

public sealed class ButtonConfig
{
    public string? Text { get; set; }
    public Action? Func { get; set; }
    public bool DoubleClick { get; set; }
    public string? Tooltip { get; set; }
}
