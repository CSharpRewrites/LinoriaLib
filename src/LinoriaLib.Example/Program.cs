using LinoriaLib;
using LinoriaLib.Addons;
using LinoriaLib.Core;
using LinoriaLib.UI;

var library = new Library();
var themeManager = new ThemeManager();
var saveManager = new SaveManager();

themeManager.SetLibrary(library);
saveManager.SetLibrary(library);

var window = library.CreateWindow(new WindowConfig
{
    Title = "Example menu",
    Center = true,
    AutoShow = true,
    TabPadding = 8,
    MenuFadeTime = 0.2
});

// Tabs
var tabs = new Dictionary<string, Tab>
{
    ["Main"] = window.AddTab("Main"),
    ["UI Settings"] = window.AddTab("UI Settings")
};

// ---------- Main tab ----------
var leftGroupBox = tabs["Main"].AddLeftGroupbox("Groupbox");

// Toggle
leftGroupBox.AddToggle("MyToggle", new ToggleConfig
{
    Text = "This is a toggle",
    Default = true,
    Tooltip = "This is a tooltip",
    Callback = value => Console.WriteLine($"[cb] MyToggle changed to: {value}")
});

library.Toggles["MyToggle"].OnChanged(() =>
{
    Console.WriteLine($"MyToggle changed to: {library.Toggles["MyToggle"].Value}");
});

library.Toggles["MyToggle"].SetValue(false);

// Buttons
var myButton = leftGroupBox.AddButton(new ButtonConfig
{
    Text = "Button",
    Func = () => Console.WriteLine("You clicked a button!"),
    DoubleClick = false,
    Tooltip = "This is the main button"
});

myButton.AddButton(new ButtonConfig
{
    Text = "Sub button",
    Func = () => Console.WriteLine("You clicked a sub button!"),
    DoubleClick = true,
    Tooltip = "This is the sub button (double click me!)"
});

// Labels & divider
leftGroupBox.AddLabel("This is a label");
leftGroupBox.AddLabel("This is a label\n\nwhich wraps its text!", true);
leftGroupBox.AddDivider();

// Slider
leftGroupBox.AddSlider("MySlider", new SliderConfig
{
    Text = "This is my slider!",
    Default = 0,
    Min = 0,
    Max = 5,
    Rounding = 1,
    Compact = false,
    Callback = value => Console.WriteLine($"[cb] MySlider was changed! New value: {value}")
});

library.Options["MySlider"].Changed += () =>
{
    var slider = (SliderOption)library.Options["MySlider"];
    Console.WriteLine($"MySlider was changed! New value: {slider.Value}");
};

((SliderOption)library.Options["MySlider"]).SetValue(3);

// Input
leftGroupBox.AddInput("MyTextbox", new InputConfig
{
    Default = "My textbox!",
    Numeric = false,
    Finished = false,
    Text = "This is a textbox",
    Tooltip = "This is a tooltip",
    Placeholder = "Placeholder text",
    Callback = value => Console.WriteLine($"[cb] Text updated. New text: {value}")
});

// Dropdowns
leftGroupBox.AddDropdown("MyDropdown", new DropdownConfig
{
    Values = new List<string> { "This", "is", "a", "dropdown" },
    Default = 1,
    Multi = false,
    Text = "A dropdown",
    Tooltip = "This is a tooltip",
    Callback = value => Console.WriteLine($"[cb] Dropdown got changed. New value: {value}")
});

leftGroupBox.AddDropdown("MyMultiDropdown", new DropdownConfig
{
    Values = new List<string> { "This", "is", "a", "dropdown" },
    Default = 1,
    Multi = true,
    Text = "A multi dropdown",
    Tooltip = "This is a tooltip",
    Callback = value => Console.WriteLine($"[cb] Multi dropdown got changed: {value}")
});

((DropdownOption)library.Options["MyMultiDropdown"]).SetValue(new Dictionary<string, bool>
{
    ["This"] = true,
    ["is"] = true
});

leftGroupBox.AddDropdown("MyPlayerDropdown", new DropdownConfig
{
    SpecialType = "Player",
    Text = "A player dropdown",
    Tooltip = "This is a tooltip",
    Callback = value => Console.WriteLine($"[cb] Player dropdown got changed: {value}")
});

// Color picker
leftGroupBox.AddLabel("Color").AddColorPicker("ColorPicker", new ColorPickerConfig
{
    Default = Color3.FromRGB(0, 255, 0),
    Title = "Some color",
    Transparency = 0,
    Callback = value => Console.WriteLine($"[cb] Color changed! {value}")
});

((ColorPickerOption)library.Options["ColorPicker"]).SetValueRGB(Color3.FromRGB(0, 255, 140));

// Keybind
leftGroupBox.AddLabel("Keybind").AddKeyPicker("KeyPicker", new KeyPickerConfig
{
    Default = "MB2",
    SyncToggleState = false,
    Mode = "Toggle",
    Text = "Auto lockpick safes",
    NoUI = false,
    Callback = value => Console.WriteLine($"[cb] Keybind clicked! {value}"),
    ChangedCallback = key => Console.WriteLine($"[cb] Keybind changed! {key}")
});

((KeyPickerOption)library.Options["KeyPicker"]).OnClick(() =>
{
    Console.WriteLine($"Keybind clicked! {((KeyPickerOption)library.Options["KeyPicker"]).GetState()}");
});

// Second groupbox with long label (demonstrates scrolling conceptually)
var leftGroupBox2 = tabs["Main"].AddLeftGroupbox("Groupbox #2");
leftGroupBox2.AddLabel("Oh no...\nThis label spans multiple lines!\n\nWe're gonna run out of UI space...\nJust kidding! Scroll down!\n\n\nHello from below!", true);

// Tabbox
var tabBox = tabs["Main"].AddRightTabbox();
var tab1 = tabBox.AddTab("Tab 1");
tab1.AddToggle("Tab1Toggle", new ToggleConfig { Text = "Tab1 Toggle" });

var tab2 = tabBox.AddTab("Tab 2");
tab2.AddToggle("Tab2Toggle", new ToggleConfig { Text = "Tab2 Toggle" });

// Dependency boxes
var rightGroupbox = tabs["Main"].AddRightGroupbox("Groupbox #3");
rightGroupbox.AddToggle("ControlToggle", new ToggleConfig { Text = "Dependency box toggle" });

var depbox = rightGroupbox.AddDependencyBox();
depbox.AddToggle("DepboxToggle", new ToggleConfig { Text = "Sub-dependency box toggle" });

var subDepbox = depbox.AddDependencyBox();
subDepbox.AddSlider("DepboxSlider", new SliderConfig
{
    Text = "Slider",
    Default = 50,
    Min = 0,
    Max = 100,
    Rounding = 0
});
subDepbox.AddDropdown("DepboxDropdown", new DropdownConfig
{
    Text = "Dropdown",
    Default = 1,
    Values = new List<string> { "a", "b", "c" }
});

depbox.SetupDependencies((library.Toggles["ControlToggle"], true));
subDepbox.SetupDependencies((library.Toggles["DepboxToggle"], true));

// ---------- UI Settings tab ----------
var menuGroup = tabs["UI Settings"].AddLeftGroupbox("Menu");

menuGroup.AddButton("Unload", () => library.Unload());
menuGroup.AddLabel("Menu bind").AddKeyPicker("MenuKeybind", new KeyPickerConfig
{
    Default = "End",
    NoUI = true,
    Text = "Menu keybind"
});

library.ToggleKeybind = (KeyPickerOption)library.Options["MenuKeybind"];

// Managers
themeManager.SetFolder("MyScriptHub");
saveManager.SetFolder("MyScriptHub/specific-game");

saveManager.IgnoreThemeSettings();
saveManager.SetIgnoreIndexes(new[] { "MenuKeybind" });

saveManager.BuildConfigSection(tabs["UI Settings"]);
themeManager.ApplyToTab(tabs["UI Settings"]);

saveManager.LoadAutoloadConfig();

// Watermark example (host would update this every frame)
library.SetWatermarkVisibility(true);
library.SetWatermark("LinoriaLib C# demo | 60 fps | 20 ms");

library.OnUnload(() =>
{
    Console.WriteLine("Unloaded!");
});

Console.WriteLine("LinoriaLib C# example initialized.");
Console.WriteLine("All options and toggles are available via library.Toggles / library.Options.");
Console.WriteLine("Press Enter to unload and exit...");
Console.ReadLine();

library.Unload();
