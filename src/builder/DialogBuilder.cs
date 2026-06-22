using System.Diagnostics;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator.Builder {
    public sealed class DialogBuilder(IWidgetFactory widgetFactory, FlyweightFactory flyweightFactory) : IContainerBuilder {
        private readonly List<ButtonConfig> _buttons = [];
        private readonly List<CheckBoxConfig> _checkBoxes = [];
        private readonly List<TextBoxConfig> _textBoxes = [];
        private readonly List<SliderConfig> _sliders = [];
        private readonly List<IUIComponent> _customWidgets = [];
        private string? _title;
        private IconSource? _icon;
        private IThemeFactory? _theme;

        public IContainerBuilder SetTitle(string title) {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            _title = title;
            return this;
        }

        public IContainerBuilder AddButton(ButtonConfig config) {
            ArgumentNullException.ThrowIfNull(config);
            _buttons.Add(config);
            return this;
        }

        public IContainerBuilder AddCheckBox(CheckBoxConfig config) {
            ArgumentNullException.ThrowIfNull(config);
            _checkBoxes.Add(config);
            return this;
        }

        public IContainerBuilder AddTextBox(TextBoxConfig config) {
            ArgumentNullException.ThrowIfNull(config);
            _textBoxes.Add(config);
            return this;
        }

        public IContainerBuilder AddSlider(SliderConfig config) {
            ArgumentNullException.ThrowIfNull(config);
            _sliders.Add(config);
            return this;
        }

        public IContainerBuilder SetIcon(IconSource source) {
            _icon = source;
            return this;
        }

        public IContainerBuilder ConfigureTheme(IThemeFactory theme) {
            _theme = theme;
            return this;
        }

        public IContainerBuilder AddCustomWidget(IUIComponent widget) {
            ArgumentNullException.ThrowIfNull(widget);
            _customWidgets.Add(widget);
            return this;
        }

        public IDialog Build() {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Validate();
            StyleKey styleKey = _theme!.Configuration.DefaultStyleKey;
            IUIStyleFlyweight style = flyweightFactory.GetFlyweight(styleKey);
            DialogComponent dialog = new("dialog-root", _title!, new Rectangle(0, 0, 480, 320), style, _theme.CreateRenderingStrategy());
            int y = 20;

            if (_icon is { } icon) {
                dialog.AddChild(new LabelComponent("dialog-icon", icon.Name, new Rectangle(16, y, 120, 24), style, _theme.CreateRenderingStrategy()));
                y += 32;
            }

            foreach (ButtonConfig button in _buttons) {
                dialog.AddChild(widgetFactory.CreateWidget(new WidgetConfig {
                    Type = WidgetType.Button,
                    Id = button.Id,
                    Text = button.Text,
                    Bounds = new Rectangle(16, y, 120, 32),
                    StyleKey = styleKey
                }));
                y += 40;
            }

            foreach (CheckBoxConfig checkBox in _checkBoxes) {
                dialog.AddChild(widgetFactory.CreateWidget(new WidgetConfig {
                    Type = WidgetType.CheckBox,
                    Id = checkBox.Id,
                    Text = checkBox.Label,
                    Bounds = new Rectangle(16, y, 200, 28),
                    StyleKey = styleKey
                }));
                y += 32;
            }

            foreach (TextBoxConfig textBox in _textBoxes) {
                dialog.AddChild(widgetFactory.CreateWidget(new WidgetConfig {
                    Type = WidgetType.TextBox,
                    Id = textBox.Id,
                    Text = textBox.Placeholder,
                    Bounds = new Rectangle(16, y, 250, 32),
                    StyleKey = styleKey
                }));
                y += 40;
            }

            foreach (SliderConfig slider in _sliders) {
                dialog.AddChild(widgetFactory.CreateWidget(new WidgetConfig {
                    Type = WidgetType.Slider,
                    Id = slider.Id,
                    Text = slider.Label,
                    Bounds = new Rectangle(16, y, 200, 24),
                    StyleKey = styleKey
                }));
                y += 32;
            }

            foreach (IUIComponent widget in _customWidgets) {
                dialog.AddChild(widget);
            }

            stopwatch.Stop();
            ApplicationTelemetrySingleton.Instance.LogOperation("Builder", "Build", stopwatch.Elapsed);
            return dialog;
        }

        private void Validate() {
            if (_theme is null) {
                throw new InvalidOperationException("Dialog cannot be built without a theme.");
            }

            if (string.IsNullOrWhiteSpace(_title)) {
                throw new InvalidOperationException("Dialog cannot be built without a title.");
            }

            if (_buttons.Count == 0) {
                throw new InvalidOperationException("Dialog must contain at least one button.");
            }
        }
    }
}
