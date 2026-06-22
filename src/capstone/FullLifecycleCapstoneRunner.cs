using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Chain;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Events;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Proxy;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Capstone;

/// <summary>
/// Финальный интеграционный раннер, демонстрирующий все ~23 паттерна вместе.
/// </summary>
public sealed class FullLifecycleCapstoneRunner {
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;
    private readonly CommandManager _commandManager;
    private readonly ApplicationTelemetrySingleton _telemetry;

    public FullLifecycleCapstoneRunner() {
        _flyweightFactory = new FlyweightFactory();
        _themeFactory = new FluentThemeFactory(_flyweightFactory);
        _widgetFactory = new StandardWidgetFactory("Fluent", _flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        _commandManager = new CommandManager();
        _telemetry = ApplicationTelemetrySingleton.Instance;
    }

    public void Run() {
        Console.WriteLine("=== FullLifecycleCapstoneRunner: Все 23 паттерна вместе ===\n");

        // 1. Init: Abstract Factory + Flyweight + Singleton
        Console.WriteLine("1. Инициализация: Abstract Factory, Flyweight, Singleton...");
        var styleKey = new StyleKey("Fluent", "Default", "Segoe UI", 14);
        var style = _flyweightFactory.GetFlyweight(styleKey);

        // 2. Build: Builder + Factory Method + Composite + Bridge + Decorator + Proxy
        Console.WriteLine("2. Построение дерева: Builder, Factory Method, Composite, Bridge, Decorator, Proxy...");
        var builder = new DialogBuilder(_widgetFactory, _flyweightFactory);
        builder.SetTitle("Capstone Dialog")
               .AddButton(new ButtonConfig { Id = "btn1", Text = "Button 1" })
               .AddButton(new ButtonConfig { Id = "btn2", Text = "Button 2" })
               .ConfigureTheme(_themeFactory);

        IUIComponent dialog = builder.Build();

        // Оборачиваем в декораторы
        if ((dialog as DialogComponent) is { } dc) {
            dialog = new RenderLogDecorator(new BorderDecorator(dc));
        }

        // 3. Interact: Chain of Responsibility + Command + State
        Console.WriteLine("3. Интерактивность: Chain of Responsibility, Command, State...");
        var validationHandler = new ValidationHandler();
        var fallbackHandler = new FallbackHandler();
        validationHandler.SetNext(fallbackHandler);

        var uiEvent = new UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn1",
            Timestamp = DateTime.UtcNow
        };

        bool handled = validationHandler.Handle(uiEvent);
        Console.WriteLine($"   Событие обработано: {handled}");

        // Команда смены состояния
        if (dialog is IUIComponent component) {
            component.TransitionTo(new State.LoadingState());
            _commandManager.Execute(new TransitionStateCommand(component, new State.NormalState()));
        }

        // 4. Snapshot: Memento
        Console.WriteLine("4. Снапшот: Memento...");
        var mementoManager = new UIMementoManager(dialog);
        mementoManager.SaveCheckpoint("before-analysis");

        // 5. Analyze: Visitor
        Console.WriteLine("5. Анализ: Visitor...");
        var metricsVisitor = new MetricsCollectorVisitor();
        dialog.Accept(metricsVisitor);
        Console.WriteLine($"   Всего узлов: {metricsVisitor.Report.TotalNodes}");
        Console.WriteLine($"   Кнопок: {metricsVisitor.Report.ButtonCount}");
        Console.WriteLine($"   Панелей: {metricsVisitor.Report.PanelCount}");

        var validatorVisitor = new DependencyValidatorVisitor();
        dialog.Accept(validatorVisitor);
        var report = validatorVisitor.GetReport();
        Console.WriteLine($"   Валидация: {(report.IsValid ? "Успешно" : "Есть нарушения")}");

        // 6. Export: AccessibilityTreeVisitor
        Console.WriteLine("6. Экспорт: AccessibilityTreeVisitor...");
        var accessibilityVisitor = new AccessibilityTreeVisitor();
        dialog.Accept(accessibilityVisitor);
        var tree = accessibilityVisitor.GetTree();
        Console.WriteLine($"   Accessibility узлов: {tree.Nodes.Count}");

        // 7. Undo: CommandManager
        Console.WriteLine("7. Отмена: CommandManager Undo...");
        var historyCountBefore = _commandManager.History.Count;
        _commandManager.Undo();
        Console.WriteLine($"   История до: {historyCountBefore}, после: {_commandManager.History.Count}");

        // 8. Restore: Memento
        Console.WriteLine("8. Восстановление: Memento Restore...");
        mementoManager.RestoreCheckpoint("before-analysis");
        Console.WriteLine("   Состояние восстановлено из чекпоинта");

        // 9. Telemetry: Singleton
        Console.WriteLine("\n9. Итоговые метрики (Singleton):");
        var counts = _telemetry.GetOperationCounts();
        foreach (var kvp in counts.OrderByDescending(k => k.Value).Take(15)) {
            Console.WriteLine($"   {kvp.Key}: {kvp.Value}");
        }

        // 10. Flyweight stats
        var fwStats = _flyweightFactory.GetStats();
        Console.WriteLine($"\n10. Flyweight статистика:");
        Console.WriteLine($"    Hits: {fwStats.Hits}, Misses: {fwStats.Misses}, Создано: {fwStats.TotalInstancesCreated}");

        Console.WriteLine("\n=== FullLifecycleCapstoneRunner завершён ===\n");
    }
}