using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Strategy;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Lifecycle;
using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator;

/// <summary>
/// Интеграционный раннер для стратегии + template method (Задача 11).
/// </summary>
public sealed class StrategyTemplateRunner {
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;
    private readonly CommandManager _commandManager;

    public StrategyTemplateRunner() {
        _flyweightFactory = new FlyweightFactory();
        _themeFactory = new FluentThemeFactory(_flyweightFactory);
        _widgetFactory = new StandardWidgetFactory("Fluent", _flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        _commandManager = new CommandManager();
    }

    public void Run() {
        Console.WriteLine("=== StrategyTemplateRunner: Strategy + Template Method ===\n");

        // 1. Строим дерево
        var builder = new DialogBuilder(_widgetFactory, _flyweightFactory);
        builder.SetTitle("Strategy Dialog")
               .AddButton(new ButtonConfig { Id = "btn1", Text = "Button 1" })
               .AddButton(new ButtonConfig { Id = "btn2", Text = "Button 2" })
               .ConfigureTheme(_themeFactory);

        IUIComponent dialog = builder.Build();

        // 2. Применяем стратегии layout
        if ((dialog as PanelComponent) is { } panel) {
            Console.WriteLine("Применение StackLayoutStrategy:");
            panel.SetLayoutStrategy(new StackLayoutStrategy(true));

            var layoutContext = new LayoutContext();
            var bounds = panel.CalculateLayout(layoutContext);

            Console.WriteLine("  Расчёт layout:");
            foreach (var (component, rect) in bounds.Take(5)) {
                Console.WriteLine($"    {component.Id}: {rect}");
            }

            // Смена стратегии
            Console.WriteLine("\nСмена на GridLayoutStrategy:");
            panel.SetLayoutStrategy(new GridLayoutStrategy(2));
            var gridBounds = panel.CalculateLayout(layoutContext);

            Console.WriteLine("  Расчёт layout:");
            foreach (var (component, rect) in gridBounds.Take(5)) {
                Console.WriteLine($"    {component.Id}: {rect}");
            }
        }

        // 3. Template Method жизненный цикл
        Console.WriteLine("\nВыполнение жизненного цикла (Template Method):");

        var standardLifecycle = new StandardComponentLifecycle();
        var complexLifecycle = new ComplexContainerLifecycle();

        var btn1 = FindComponent(dialog, "btn1");
        if (btn1 is not null) {
            var context = new UIContext(btn1, ApplicationTelemetrySingleton.Instance, null);
            Console.WriteLine("  StandardComponentLifecycle для Button:");
            standardLifecycle.ExecuteLifecycle(context);
        }

        if (dialog is IContainerComponent container) {
            complexLifecycle.SetLayoutStrategy(new StackLayoutStrategy(true));
            var context = new UIContext(dialog, ApplicationTelemetrySingleton.Instance, null);
            Console.WriteLine("  ComplexContainerLifecycle для Dialog:");
            complexLifecycle.ExecuteLifecycle(context);
        }

        // 4. Memento
        var mementoManager = new UIMementoManager(dialog);
        mementoManager.SaveCheckpoint("after-strategy-template");

        // 5. Command для смены стратегии
        Console.WriteLine("\nCommand для смены стратегии:");
        if (dialog is IContainerComponent c) {
            var newStrategy = new FreeFormLayoutStrategy();
            _commandManager.Execute(new SetLayoutStrategyCommand(c, newStrategy));
            Console.WriteLine($"  Команда выполнена: {_commandManager.History.Count}");
        }

        Console.WriteLine($"\nЧекпоинтов: {mementoManager.History.Count}");
        Console.WriteLine("=== StrategyTemplateRunner завершён ===\n");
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
