using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Mediator;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.Strategy;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator.Lifecycle;

/// <summary>
/// Интеграционный раннер для демонстрации Strategy + Template Method + все остальные паттерны.
/// </summary>
public sealed class LifecycleStrategyRunner {
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;
    private readonly CommandManager _commandManager;
    private readonly ApplicationTelemetrySingleton _telemetry;

    public LifecycleStrategyRunner() {
        _flyweightFactory = new FlyweightFactory();
        _themeFactory = new FluentThemeFactory(_flyweightFactory);
        _widgetFactory = new StandardWidgetFactory("Fluent", _flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        _commandManager = new CommandManager();
        _telemetry = ApplicationTelemetrySingleton.Instance;
    }

    public void Run() {
        Console.WriteLine("=== LifecycleStrategyRunner: Strategy + Template Method Integration ===\n");

        // 1. Строим дерево через Builder
        var builder = new DialogBuilder(_widgetFactory, _flyweightFactory);
        var director = new ErrorDialogDirector(_themeFactory);
        IUIComponent dialog = director.Construct(builder);

        // 2. Назначаем StackLayoutStrategy панели
        if ((dialog as PanelComponent) is { } panel) {
            panel.SetLayoutStrategy(new StackLayoutStrategy(true));
        }

        // 3. Создаём жизненный цикл для контейнера
        var containerLifecycle = new ComplexContainerLifecycle();
        containerLifecycle.SetLayoutStrategy(new StackLayoutStrategy(true));

        // 4. Выполняем жизненный цикл
        var telemetry = ApplicationTelemetrySingleton.Instance;
        var context = new UIContext(dialog, telemetry, null);

        Console.WriteLine("Выполнение жизненного цикла контейнера:");
        containerLifecycle.ExecuteLifecycle(context);

        // 5. Демонстрируем смену стратегии через Command
        Console.WriteLine("\nСмена стратегии на GridLayout:");
        var newStrategy = new GridLayoutStrategy(3);
        if (dialog is IContainerComponent container) {
            _commandManager.Execute(new SetLayoutStrategyCommand(container, newStrategy));
        }

        // 6. Повторное выполнение жизненного цикла
        Console.WriteLine("\nПовторное выполнение жизненного цикла с новой стратегией:");
        containerLifecycle.ExecuteLifecycle(context);

        // 7. Memento: сохраняем снапшот
        var mementoManager = new UIMementoManager(dialog);
        mementoManager.SaveCheckpoint("after-first-lifecycle");

        // 8. Observer: подписываемся на изменения
        if (dialog is UIComponentBase componentBase) {
            var subject = componentBase.GetType()
                .GetField("_subject", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.GetValue(componentBase) as SafeObserverSubject;
            subject?.Attach(new LifecycleTelemetryObserver(telemetry));
        }

        // 9. Вывод метрик
        Console.WriteLine("\n=== Метрики ===");
        var counts = telemetry.GetOperationCounts();
        foreach (var kvp in counts.Where(k => k.Key.Contains("Lifecycle")).Take(10)) {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }

        Console.WriteLine($"\nКоманд в истории: {_commandManager.History.Count}");
        Console.WriteLine($"Чекпоинтов: {mementoManager.History.Count}");

        Console.WriteLine("\n=== LifecycleStrategyRunner завершён ===\n");
    }
}

/// <summary>
/// Команда для смены стратегии layout.
/// </summary>
public sealed class SetLayoutStrategyCommand : IUICommand {
    private readonly IContainerComponent _container;
    private readonly ILayoutStrategy _newStrategy;
    private ILayoutStrategy? _oldStrategy;

    public SetLayoutStrategyCommand(IContainerComponent container, ILayoutStrategy newStrategy) {
        _container = container;
        _newStrategy = newStrategy;
    }

    public string Description => $"SetLayoutStrategy: {_newStrategy.GetType().Name}";

    public void Execute() {
        // Сохраняем старую стратегию (упрощённо - всегда FreeForm)
        _oldStrategy = new FreeFormLayoutStrategy();
        _container.SetLayoutStrategy(_newStrategy);
    }

    public void Undo() {
        if (_oldStrategy is not null) {
            _container.SetLayoutStrategy(_oldStrategy);
        }
    }
}

/// <summary>
/// Наблюдатель для логирования изменений жизненного цикла.
/// </summary>
public sealed class LifecycleTelemetryObserver : IUIStateObserver {
    private readonly IApplicationTelemetry _telemetry;

    public LifecycleTelemetryObserver(IApplicationTelemetry telemetry) {
        _telemetry = telemetry;
    }

    public void OnStateChange(IUIComponent component, UIStateChangeData data) {
        _telemetry.LogOperation("LifecycleObserver", data.StateType, TimeSpan.Zero, $"{component.Id}:{data.NewValue}");
    }

    public void OnError(IUIComponent component, Exception error) {
        _telemetry.LogOperation("LifecycleObserver", "Error", TimeSpan.Zero, error.Message);
    }

    public void Dispose() { }
}