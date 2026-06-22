using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Proxy;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator;

/// <summary>
/// Интеграционный раннер для Visitor + Capstone (Задача 12: Финал).
/// </summary>
public sealed class VisitorCapstoneRunner {
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;
    private readonly CommandManager _commandManager;

    public VisitorCapstoneRunner() {
        _flyweightFactory = new FlyweightFactory();
        _themeFactory = new FluentThemeFactory(_flyweightFactory);
        _widgetFactory = new StandardWidgetFactory("Fluent", _flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        _commandManager = new CommandManager();
    }

    public void Run() {
        Console.WriteLine("=== VisitorCapstoneRunner: Visitor + Capstone ===\n");

        // 1. Строим сложное дерево
        var builder = new DialogBuilder(_widgetFactory, _flyweightFactory);
        builder.SetTitle("Capstone Dialog")
               .AddButton(new ButtonConfig { Id = "btn1", Text = "Button 1" })
               .AddButton(new ButtonConfig { Id = "btn2", Text = "Button 2" })
               .AddCheckBox(new CheckBoxConfig { Id = "chk1", Label = "Check 1" })
               .AddTextBox(new TextBoxConfig { Id = "txt1", Placeholder = "Text 1" })
               .ConfigureTheme(_themeFactory);

        IUIComponent dialog = builder.Build();

        // Добавляем вложенные панели
        var rootPanel = dialog as PanelComponent;
        if (rootPanel is not null) {
            for (int i = 0; i < 5; i++) {
                var panel = new PanelComponent($"panel{i}", $"Panel {i}", new Rectangle(i * 20, i * 20, 100, 80),
                    _flyweightFactory.GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14)),
                    new Rendering.RecordingRenderingStrategy("Test"));

                for (int j = 0; j < 3; j++) {
                    panel.AddChild(new ButtonComponent($"p{i}b{j}", $"Btn {i}{j}", new Rectangle(j * 10, 0, 60, 25),
                        _flyweightFactory.GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14)),
                        new Rendering.RecordingRenderingStrategy("Test")));
                }

                rootPanel.AddChild(panel);
            }
        }

        // 2. Visitor: MetricsCollector
        Console.WriteLine("Visitor: MetricsCollectorVisitor");
        var metricsVisitor = new MetricsCollectorVisitor();
        ((IUIComponent)dialog).Accept(metricsVisitor);

        var report = metricsVisitor.Report;
        Console.WriteLine($"  Total Nodes: {report.TotalNodes}");
        Console.WriteLine($"  Button Count: {report.ButtonCount}");
        Console.WriteLine($"  Panel Count: {report.PanelCount}");
        Console.WriteLine($"  CheckBox Count: {report.CheckBoxCount}");
        Console.WriteLine($"  TextBox Count: {report.TextBoxCount}");

        // 3. Visitor: DependencyValidator
        Console.WriteLine("\nVisitor: DependencyValidatorVisitor");
        var validatorVisitor = new DependencyValidatorVisitor();
        ((IUIComponent)dialog).Accept(validatorVisitor);

        var validationReport = validatorVisitor.GetReport();
        Console.WriteLine($"  Valid: {validationReport.IsValid}");
        Console.WriteLine($"  Violations: {validationReport.Violations.Count}");

        // 4. Visitor: AccessibilityTree
        Console.WriteLine("\nVisitor: AccessibilityTreeVisitor");
        var accessibilityVisitor = new AccessibilityTreeVisitor();
        ((IUIComponent)dialog).Accept(accessibilityVisitor);

        var tree = accessibilityVisitor.GetTree();
        Console.WriteLine($"  Accessibility Nodes: {tree.Nodes.Count}");

        // 5. Visitor: ExportVisitor (новый)
        Console.WriteLine("\nVisitor: ExportVisitor");
        var exportVisitor = new ExportVisitor();
        ((IUIComponent)dialog).Accept(exportVisitor);
        Console.WriteLine($"  Exported {exportVisitor.NodeCount} nodes");

        // 6. Memento после Visitor
        Console.WriteLine("\nMemento после Visitor:");
        var mementoManager = new UIMementoManager((IUIComponent)dialog);
        mementoManager.SaveCheckpoint("after-visitors");

        // 7. Command + Visitor
        Console.WriteLine("\nCommand + Visitor:");
        var btn1 = FindComponent(dialog, "btn1");
        if (btn1 is not null) {
            _commandManager.Execute(new MoveComponentCommand(btn1, new Point(50, 50)));
            Console.WriteLine($"  Команда выполнена: {_commandManager.History.Count}");
        }

        // Повторный Visitor после изменений
        ((IUIComponent)dialog).Accept(metricsVisitor);
        Console.WriteLine($"  Total Nodes после изменений: {metricsVisitor.Report.TotalNodes}");

        // 8. Telemetry
        Console.WriteLine("\nTelemetry:");
        var telemetry = ApplicationTelemetrySingleton.Instance;
        var counts = telemetry.GetOperationCounts();
        foreach (var kvp in counts.Where(k => k.Key.Contains("Visitor")).Take(5)) {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }

        Console.WriteLine($"\nЧекпоинтов: {mementoManager.History.Count}");
        Console.WriteLine("=== VisitorCapstoneRunner завершён ===\n");
    }

    private static IUIComponent? FindComponent(IUIComponent root, string id) {
        if (root.Id == id) return root;
        if (root is IContainerComponent container) {
            foreach (var child in container.Children) {
                var found = FindComponent(child, id);
                if (found is not null) return found;
            }
        }
        return null;
    }
}

/// <summary>
/// Пример нового Visitor для экспорта данных.
/// </summary>
public sealed class ExportVisitor : IUIComponentVisitor {
    public int NodeCount { get; private set; }

    public void Visit(ButtonComponent button) => NodeCount++;
    public void Visit(CheckBoxComponent checkBox) => NodeCount++;
    public void Visit(TextBoxComponent textBox) => NodeCount++;
    public void Visit(SliderComponent slider) => NodeCount++;
    public void Visit(LabelComponent label) => NodeCount++;
    public void Visit(PanelComponent panel) => NodeCount++;
    public void Visit(DialogComponent dialog) => NodeCount++;
    public void Visit(ProxyComponent proxy) => NodeCount++;
    public void Visit(DecoratorComponent decorator) => NodeCount++;
}