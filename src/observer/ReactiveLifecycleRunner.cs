using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Mediator;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.State;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator;

/// <summary>
/// Интеграционный раннер для реактивного жизненного цикла (Задача 10: Observer + State).
/// </summary>
public sealed class ReactiveLifecycleRunner {
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;
    private readonly CommandManager _commandManager;
    private readonly ApplicationTelemetrySingleton _telemetry;

    public ReactiveLifecycleRunner() {
        _flyweightFactory = new FlyweightFactory();
        _themeFactory = new FluentThemeFactory(_flyweightFactory);
        _widgetFactory = new StandardWidgetFactory("Fluent", _flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        _commandManager = new CommandManager();
        _telemetry = ApplicationTelemetrySingleton.Instance;
    }

    public void Run() {
        Console.WriteLine("=== ReactiveLifecycleRunner: Observer + State ===\n");

        // 1. Строим дерево
        var builder = new DialogBuilder(_widgetFactory, _flyweightFactory);
        builder.SetTitle("Reactive Dialog")
               .AddButton(new ButtonConfig { Id = "btn1", Text = "Button 1" })
               .AddButton(new ButtonConfig { Id = "btn2", Text = "Button 2" })
               .ConfigureTheme(_themeFactory);

        IDialog dialog = builder.Build();

        // 2. Подписываем Observer на изменения состояния
        var btn1 = FindComponent(dialog, "btn1");
        if (btn1 is UIComponentBase componentBase) {
            var subjectField = typeof(UIComponentBase).GetField("_subject",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var subject = subjectField?.GetValue(componentBase) as SafeObserverSubject;

            if (subject is not null) {
                subject.Attach(new ReactiveStateObserver(_telemetry));
                Console.WriteLine("Observer подписан на изменения состояния btn1");
            }
        }

        // 3. Симулируем реактивные изменения состояния
        Console.WriteLine("\nСимуляция изменений состояния:");

        if (btn1 is not null) {
            ChangeState(btn1, new LoadingState(), "Загрузка...");
            ChangeState(btn1, new NormalState(), "Нормальное");
            ChangeState(btn1, new ErrorState("Test error"), "Ошибка");
            ChangeState(btn1, new NormalState(), "Восстановлено");
        }

        // 4. Command + State + Observer интеграция
        Console.WriteLine("\nCommand → State → Observer интеграция:");

        if (btn1 is not null) {
            var command = new TransitionStateCommand(btn1, new LoadingState());
            _commandManager.Execute(command);

            Console.WriteLine($"  Состояние: {btn1.StateName}");
        }

        // 5. Memento + State
        Console.WriteLine("\nMemento + State:");
        var mementoManager = new UIMementoManager(dialog);
        mementoManager.SaveCheckpoint("before-state-changes");

        if (btn1 is not null) {
            btn1.TransitionTo(new ErrorState("Error for memento test"));
            Console.WriteLine($"  Состояние после изменения: {btn1.StateName}");

            mementoManager.RestoreCheckpoint("before-state-changes");
            Console.WriteLine($"  Состояние после restore: {btn1.StateName}");
        }

        // 6. Telemetry статистика
        Console.WriteLine("\nTelemetry статистика:");
        var counts = _telemetry.GetOperationCounts();
        foreach (var kvp in counts.Where(k => k.Key.Contains("State") || k.Key.Contains("Observer")).Take(10)) {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }

        Console.WriteLine($"\nЧекпоинтов: {mementoManager.History.Count}");
        Console.WriteLine($"Команд в истории: {_commandManager.History.Count}");

        Console.WriteLine("\n=== ReactiveLifecycleRunner завершён ===\n");
    }

    private void ChangeState(IUIComponent component, IComponentState state, string description) {
        Console.WriteLine($"  > {description}");
        component.TransitionTo(state);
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

    private sealed class ReactiveStateObserver : IUIStateObserver {
        private readonly IApplicationTelemetry _telemetry;

        public ReactiveStateObserver(IApplicationTelemetry telemetry) {
            _telemetry = telemetry;
        }

        public void OnStateChange(IUIComponent component, UIStateChangeData data) {
            _telemetry.LogOperation("ReactiveStateObserver", $"{data.StateType}:{data.NewValue}", TimeSpan.Zero, component.Id);
            Console.WriteLine($"    [Observer] {component.Id}: {data.StateType} → {data.NewValue}");
        }

        public void OnError(IUIComponent component, Exception error) {
            _telemetry.LogOperation("ReactiveStateObserver", "Error", TimeSpan.Zero, error.Message);
        }

        public void Dispose() { }
    }
}