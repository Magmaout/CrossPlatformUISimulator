using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Chain;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Events;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Mediator;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator;

/// <summary>
/// Интеграционный раннер для интерактивной симуляции (Задача 7: Chain of Responsibility + Command).
/// </summary>
public sealed class InteractiveSimulationRunner {
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;
    private readonly CommandManager _commandManager;
    private readonly IUIEventHandler _chain;
    private readonly IUIComponentMediator _mediator;
    private IContainerComponent? _root;

    public InteractiveSimulationRunner() {
        _flyweightFactory = new FlyweightFactory();
        _themeFactory = new FluentThemeFactory(_flyweightFactory);
        _widgetFactory = new StandardWidgetFactory("Fluent", _flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        _commandManager = new CommandManager();

        // Строим корневой компонент для роутинга
        _root = new PanelComponent("root", "Root", new Rectangle(0, 0, 400, 300),
            _flyweightFactory.GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14)),
            new Rendering.RecordingRenderingStrategy("Test"));

        // Строим цепочку обработчиков
        var validationHandler = new ValidationHandler();
        var routingHandler = new RoutingHandler(_root);
        var throttlingHandler = new ThrottlingHandler(TimeSpan.FromMilliseconds(50));
        var fallbackHandler = new FallbackHandler();

        validationHandler.SetNext(routingHandler);
        routingHandler.SetNext(throttlingHandler);
        throttlingHandler.SetNext(fallbackHandler);
        _chain = validationHandler;

        // Создаём медиатор
        var router = new PredicateEventRouter();
        _mediator = new EventDrivenMediator(router);
    }

    public void Run() {
        Console.WriteLine("=== InteractiveSimulationRunner: Chain + Command + Mediator ===\n");

        // 1. Строим дерево
        var builder = new DialogBuilder(_widgetFactory, _flyweightFactory);
        builder.SetTitle("Interactive Dialog")
               .AddButton(new ButtonConfig { Id = "btn1", Text = "Button 1" })
               .AddButton(new ButtonConfig { Id = "btn2", Text = "Button 2" })
               .AddCheckBox(new CheckBoxConfig { Id = "chk1", Label = "Check 1" })
               .ConfigureTheme(_themeFactory);

        IDialog dialog = builder.Build();

        // 2. Подписываем компоненты через медиатор
        var btn1 = FindComponent(dialog, "btn1");
        var btn2 = FindComponent(dialog, "btn2");

        if (btn1 is not null) {
            _mediator.Subscribe(btn1, new Subscription(
                e => e.EventType == "click",
                (c, e) => {
                    Console.WriteLine($"  [Mediator] {c.Id} получил click");
                    _commandManager.Execute(new TransitionStateCommand(c, new State.LoadingState()));
                }
            ));
        }

        if (btn2 is not null) {
            _mediator.Subscribe(btn2, new Subscription(
                e => e.EventType == "click",
                (c, e) => {
                    Console.WriteLine($"  [Mediator] {c.Id} получил click");
                    _commandManager.Execute(new MoveComponentCommand(c, new Point(100, 100)));
                }
            ));
        }

        // 3. Симулируем интерактивность
        Console.WriteLine("Симуляция событий:");

        SimulateEvent("click", "btn1");
        SimulateEvent("click", "btn2");
        SimulateEvent("hover", "btn1");
        SimulateEvent("click", "chk1");
        SimulateEvent("unknown", "btn1");

        // 4. Выводим статистику
        Console.WriteLine($"\nКоманд в истории: {_commandManager.History.Count}");

        Console.WriteLine("\nИстория команд:");
        foreach (var cmd in _commandManager.History.Take(10)) {
            Console.WriteLine($"  - {cmd.Description}");
        }

        // 5. Undo
        Console.WriteLine("\nUndo последней команды:");
        _commandManager.Undo();
        Console.WriteLine($"  Осталось команд: {_commandManager.History.Count}");

        // 6. Memento
        var mementoManager = new Memento.UIMementoManager(dialog);
        mementoManager.SaveCheckpoint("after-interaction");

        Console.WriteLine($"\nЧекпоинтов: {mementoManager.History.Count}");

        Console.WriteLine("\n=== InteractiveSimulationRunner завершён ===\n");
    }

    private void SimulateEvent(string eventType, string targetId) {
        Console.WriteLine($"\n> Событие: {eventType} → {targetId}");

        var uiEvent = new UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = eventType,
            TargetComponentId = targetId,
            Timestamp = DateTime.UtcNow
        };

        bool handled = _chain.Handle(uiEvent);

        // Нотифицируем медиатор - ищем компонент в дереве _root
        var target = _root is not null ? FindComponent(_root, targetId) : null;
        if (target is not null) {
            _mediator.Notify(target, uiEvent);
        }

        Console.WriteLine($"  Обработано: {handled}");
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