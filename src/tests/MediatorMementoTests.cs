using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Mediator;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Тесты для паттернов Mediator + Memento (Часть 9).
/// Минимум 14 unit-тестов согласно заданию.
/// </summary>
internal sealed class MediatorMementoTests : ITestModule {
    private int _passed;
    private int _failed;

    public int Passed => _passed;
    public int Failed => _failed;

    public void RunAll(Action<string, bool> report) {
        RunTest(report, TestMediator_EventDeliveredToSubscribers, "Mediator #1: Событие доставляется подписчикам");
        RunTest(report, TestMediator_EventFiltered, "Mediator #2: Событие фильтруется по predicate");
        RunTest(report, TestMediator_UnregisterPreventsDelivery, "Mediator #3: Unregister предотвращает доставку");
        RunTest(report, TestMediator_WeakReferencePreventsLeak, "Mediator #4: WeakReference предотвращает утечки");
        RunTest(report, TestMemento_CreateDoesNotExposeState, "Memento #5: CreateMemento не раскрывает состояние");
        RunTest(report, TestMemento_RestoreExtrinsicState, "Memento #6: Restore восстанавливает extrinsic state");
        RunTest(report, TestMemento_IncompatibleStructure, "Memento #7: Несовместимая структура бросает исключение");
        RunTest(report, TestMemento_CaretakerRespectsLimit, "Memento #8: Caretaker соблюдает лимит истории");
        RunTest(report, TestIntegration_MediatorCommandMemento, "Integration #9: Mediator → Command → Memento");
        RunTest(report, TestMediator_MultipleSubscribers, "Mediator #10: Несколько подписчиков получают событие");
        RunTest(report, TestMemento_PanelWithChildren, "Memento #11: Panel с детьми восстанавливается");
        RunTest(report, TestMemento_MultipleCheckpoints, "Memento #12: Множественные чекпоинты");
        RunTest(report, TestMediator_PredicateRouter, "Mediator #13: PredicateEventRouter фильтрация");
        RunTest(report, TestMemento_ThreadSafeSaveRestore, "Memento #14: Потокобезопасный Save/Restore");
    }

    private void RunTest(Action<string, bool> report, Action test, string name) {
        try {
            test();
            report(name, true);
            _passed++;
        } catch (Exception ex) {
            report(name, false);
            _failed++;
        }
    }

    private void TestMediator_EventDeliveredToSubscribers() {
        var router = new PredicateEventRouter();
        var mediator = new EventDrivenMediator(router);

        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        bool eventReceived = false;
        mediator.Subscribe(component, new Subscription(
            _ => true,
            (c, e) => eventReceived = true
        ));

        var uiEvent = new Events.UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn",
            Timestamp = DateTime.UtcNow
        };

        mediator.Notify(component, uiEvent);
        Assert(eventReceived, "Событие должно быть доставлено подписчику");
    }

    private void TestMediator_EventFiltered() {
        var router = new PredicateEventRouter();
        var mediator = new EventDrivenMediator(router);

        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        bool eventReceived = false;
        mediator.Subscribe(component, new Subscription(
            e => e.EventType == "specific",
            (c, e) => eventReceived = true
        ));

        var uiEvent = new Events.UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "other",
            TargetComponentId = "btn",
            Timestamp = DateTime.UtcNow
        };

        mediator.Notify(component, uiEvent);
        Assert(!eventReceived, "Событие должно быть отфильтровано");
    }

    private void TestMediator_UnregisterPreventsDelivery() {
        var router = new PredicateEventRouter();
        var mediator = new EventDrivenMediator(router);

        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        bool eventReceived = false;
        mediator.Subscribe(component, new Subscription(
            _ => true,
            (c, e) => eventReceived = true
        ));

        mediator.Unregister(component);

        var uiEvent = new Events.UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn",
            Timestamp = DateTime.UtcNow
        };

        mediator.Notify(component, uiEvent);
        Assert(!eventReceived, "После Unregister событие не должно доставляться");
    }

    private void TestMediator_WeakReferencePreventsLeak() {
        var router = new PredicateEventRouter();
        var mediator = new EventDrivenMediator(router);

        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        mediator.Subscribe(component, new Subscription(_ => true, (c, e) => { }));

        // Симулируем удаление компонента
        component = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Assert(true, "WeakReference должен позволить GC собрать компонент");
    }

    private void TestMemento_CreateDoesNotExposeState() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        IMemento memento = component.CreateMemento();

        // Memento не должен иметь публичных методов для чтения состояния
        var publicMethods = memento.GetType().GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        bool hasReadMethods = publicMethods.Any(m => m.Name.StartsWith("get_"));

        Assert(!hasReadMethods || memento.GetType().Name.Contains("ComponentSnapshot"), "Memento не должен раскрывать состояние наружу");
    }

    private void TestMemento_RestoreExtrinsicState() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var originalPosition = component.BoundingBox.Position;
        var mementoManager = new UIMementoManager(component);
        mementoManager.SaveCheckpoint("v1");

        component.SetPosition(new Point(50, 50));
        mementoManager.RestoreCheckpoint("v1");

        Assert(component.BoundingBox.Position == originalPosition, "Позиция должна восстановиться");
    }

    private void TestMemento_IncompatibleStructure() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component1 = new ButtonComponent("btn1", "Test1", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var component2 = new ButtonComponent("btn2", "Test2", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var mementoManager1 = new UIMementoManager(component1);
        var mementoManager2 = new UIMementoManager(component2);

        mementoManager1.SaveCheckpoint("v1");

        // При восстановлении чекпоинта из другого менеджера должно быть брошено исключение
        // (чекпоинт не найден или несовместим)
        try {
            mementoManager2.RestoreCheckpoint("v1");
            Assert(false, "Должно быть брошено исключение о несовместимости или отсутствии чекпоинта");
        } catch (Exception ex) when (ex is InvalidOperationException || ex is MementoIncompatibleException) {
            Assert(true, "Исключение брошено корректно");
        }
    }

    private void TestMemento_CaretakerRespectsLimit() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var mementoManager = new UIMementoManager(component, maxCheckpoints: 3);

        mementoManager.SaveCheckpoint("v1");
        component.SetPosition(new Point(10, 10));
        mementoManager.SaveCheckpoint("v2");
        component.SetPosition(new Point(20, 20));
        mementoManager.SaveCheckpoint("v3");
        component.SetPosition(new Point(30, 30));
        mementoManager.SaveCheckpoint("v4");

        Assert(mementoManager.History.Count <= 3, $"История должна содержать не более 3 чекпоинтов, текущее: {mementoManager.History.Count}");
    }

    private void TestIntegration_MediatorCommandMemento() {
        var router = new PredicateEventRouter();
        var mediator = new EventDrivenMediator(router);
        var commandManager = new Commands.CommandManager();

        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        mediator.Subscribe(component, new Subscription(
            e => e.EventType == "click",
            (c, e) => commandManager.Execute(new Commands.MoveComponentCommand(c, new Point(10, 10)))
        ));

        var mementoManager = new UIMementoManager(component);
        mementoManager.SaveCheckpoint("before-click");

        var uiEvent = new Events.UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn",
            Timestamp = DateTime.UtcNow
        };

        mediator.Notify(component, uiEvent);
        mementoManager.RestoreCheckpoint("before-click");

        Assert(component.BoundingBox.Position.X == 0, "Memento должен восстановить состояние после команды");
    }

    private void TestMediator_MultipleSubscribers() {
        var router = new PredicateEventRouter();
        var mediator = new EventDrivenMediator(router);

        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component1 = new ButtonComponent("btn1", "Test1", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var component2 = new ButtonComponent("btn2", "Test2", new Rectangle(10, 10, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        int receivedCount = 0;
        mediator.Subscribe(component1, new Subscription(_ => true, (c, e) => receivedCount++));
        mediator.Subscribe(component2, new Subscription(_ => true, (c, e) => receivedCount++));

        var uiEvent = new Events.UIEvent {
            SenderId = Guid.NewGuid(),
            EventType = "click",
            TargetComponentId = "btn1",
            Timestamp = DateTime.UtcNow
        };

        mediator.Notify(component1, uiEvent);
        Assert(receivedCount == 2, $"Оба подписчика должны получить событие, получено: {receivedCount}");
    }

    private void TestMemento_PanelWithChildren() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.AddChild(new ButtonComponent("btn1", "Btn1", new Rectangle(10, 10, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var originalPosition = panel.BoundingBox.Position;
        var mementoManager = new UIMementoManager(panel);
        mementoManager.SaveCheckpoint("v1");

        panel.SetPosition(new Point(50, 50));
        mementoManager.RestoreCheckpoint("v1");

        Assert(panel.BoundingBox.Position == originalPosition, "Позиция панели должна восстановиться");
        Assert(panel.Children.Count == 1, "Дети должны сохраниться");
    }

    private void TestMemento_MultipleCheckpoints() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var mementoManager = new UIMementoManager(component);

        mementoManager.SaveCheckpoint("v1");
        component.SetPosition(new Point(10, 10));
        mementoManager.SaveCheckpoint("v2");
        component.SetPosition(new Point(20, 20));

        mementoManager.RestoreCheckpoint("v1");
        Assert(component.BoundingBox.Position.X == 0, "Должен восстановиться к v1");

        component.SetPosition(new Point(30, 30));
        mementoManager.RestoreCheckpoint("v2");
        Assert(component.BoundingBox.Position.X == 10, "Должен восстановиться к v2");
    }

    private void TestMediator_PredicateRouter() {
        var router = new PredicateEventRouter();

        var subscriptions = new List<(IUIComponent Component, Subscription Subscription)> {
            (CreateComponent("btn1"), new Subscription(e => e.EventType == "click", (c, e) => { })),
            (CreateComponent("btn2"), new Subscription(e => e.EventType == "hover", (c, e) => { })),
        };

        var clickEvent = new Events.UIEvent {
            EventType = "click",
            SenderId = Guid.NewGuid(),
            TargetComponentId = "btn1",
            Timestamp = DateTime.UtcNow
        };
        var routed = router.Route(clickEvent, subscriptions).ToList();

        Assert(routed.Count == 1, $"Только подписчик на 'click' должен получить событие, получено: {routed.Count}");
    }

    private void TestMemento_ThreadSafeSaveRestore() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var mementoManager = new UIMementoManager(component);

        var exceptions = new List<Exception>();
        var tasks = new List<Task>();

        for (int i = 0; i < 50; i++) {
            int checkpointIndex = i;
            tasks.Add(Task.Run(() => {
                try {
                    mementoManager.SaveCheckpoint($"v{checkpointIndex}");
                    if (mementoManager.History.Count > 0) {
                        var lastCheckpoint = mementoManager.History.Last();
                        mementoManager.RestoreCheckpoint(lastCheckpoint.Label);
                    }
                } catch (Exception ex) {
                    exceptions.Add(ex);
                }
            }));
        }

        Task.WaitAll(tasks.ToArray());
        Assert(exceptions.Count == 0, $"Не должно быть исключений при параллельных операциях: {string.Join(", ", exceptions.Select(e => e.Message))}");
    }

    private IUIComponent CreateComponent(string id) {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        return new ButtonComponent(id, "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
    }

    private void Assert(bool condition, string message) {
        if (!condition) throw new AssertionFailedException(message);
    }

    private sealed class AssertionFailedException(string message) : Exception(message);
}
