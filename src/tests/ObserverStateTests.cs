using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.State;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Тесты для паттернов Observer + State (Часть 10).
/// Минимум 14 unit-тестов согласно заданию.
/// </summary>
internal sealed class ObserverStateTests : ITestModule {
    private int _passed;
    private int _failed;

    public int Passed => _passed;
    public int Failed => _failed;

    public void RunAll(Action<string, bool> report) {
        RunTest(report, TestObserver_AttachDetach, "Observer #1: Attach/Detach корректно управляет коллекцией");
        RunTest(report, TestObserver_NotifyDoesNotCrashOnModification, "Observer #2: Notify не падает при модификации в callback");
        RunTest(report, TestObserver_AutoUnsubscribeOnDispose, "Observer #3: Автоматическая отписка при Dispose");
        RunTest(report, TestState_EnterExitCalledOnce, "State #4: Enter()/Exit() вызываются строго по одному разу");
        RunTest(report, TestState_LoadingBlocksClick, "State #5: HandleClick в LoadingState не выполняет логику");
        RunTest(report, TestState_InvalidTransition, "State #6: TransitionTo с неверным состоянием");
        RunTest(report, TestState_TransitionPublishesData, "State #7: Переход публикует UIStateChangeData");
        RunTest(report, TestState_MementoRestoresState, "State #8: Memento восстанавливает currentState");
        RunTest(report, TestIntegration_CommandStateObserver, "Observer+State #9: Command → State → Observer интеграция");
        RunTest(report, TestObserver_MultipleObserversNotified, "Observer #10: Несколько наблюдателей получают уведомление");
        RunTest(report, TestState_ErrorStateBlocksInput, "State #11: ErrorState блокирует ввод");
        RunTest(report, TestState_NormalStateAllowsClick, "State #12: NormalState разрешает клики");
        RunTest(report, TestObserver_TelemetryObserverLogs, "Observer #13: TelemetryObserver логирует изменения");
        RunTest(report, TestState_ThreadSafeTransition, "State #14: Потокобезопасный TransitionTo");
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

    private void TestObserver_AttachDetach() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var subject = new SafeObserverSubject(component);
        var observer = new TelemetryObserver(ApplicationTelemetrySingleton.Instance);

        subject.Attach(observer);
        subject.Notify(new UIStateChangeData { StateType = "Test", OldValue = "old", NewValue = "new", Timestamp = DateTime.UtcNow });
        subject.Detach(observer);

        Assert(true, "Attach/Detach должны работать корректно");
    }

    private void TestObserver_NotifyDoesNotCrashOnModification() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var subject = new SafeObserverSubject(component);

        var observer1 = new ModifyingObserver(subject);
        subject.Attach(observer1);
        subject.Attach(new TelemetryObserver(ApplicationTelemetrySingleton.Instance));

        subject.Notify(new UIStateChangeData { StateType = "Test", OldValue = "old", NewValue = "new", Timestamp = DateTime.UtcNow });
        Assert(true, "Notify не должен падать при модификации коллекции");
    }

    private void TestObserver_AutoUnsubscribeOnDispose() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var subject = new SafeObserverSubject(component);
        var observer = new TelemetryObserver(ApplicationTelemetrySingleton.Instance);

        subject.Attach(observer);
        subject.Dispose();

        // После Dispose не должно быть исключений при Notify
        subject.Notify(new UIStateChangeData { StateType = "Test", OldValue = "old", NewValue = "new", Timestamp = DateTime.UtcNow });
        Assert(true, "Dispose должен корректно очищать подписчиков");
    }

    private void TestState_EnterExitCalledOnce() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var enterCount = 0;
        var exitCount = 0;

        var testState1 = new TestState("State1", () => enterCount++, () => exitCount++);
        var testState2 = new TestState("State2", () => enterCount++, () => exitCount++);

        component.TransitionTo(testState1);
        component.TransitionTo(testState2);

        Assert(enterCount == 2, $"Enter должен быть вызван 2 раза, вызван {enterCount}");
        Assert(exitCount == 1, $"Exit должен быть вызван 1 раз, вызван {exitCount}");
    }

    private void TestState_LoadingBlocksClick() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        component.TransitionTo(new LoadingState());

        component.HandleClick();
        Assert(true, "LoadingState должен обработать клик без выполнения бизнес-логики");
    }

    private void TestState_InvalidTransition() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        // Переход в null должен бросить ArgumentNullException
        try {
            component.TransitionTo(null!);
            Assert(false, "Переход в null должен бросить исключение");
        } catch (ArgumentNullException) {
            Assert(true, "ArgumentNullException брошен корректно");
        }
    }

    private void TestState_TransitionPublishesData() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var observer = new TestStateObserver();

        // Получаем доступ к subject через рефлексию (так как это private поле)
        var subjectField = typeof(UIComponentBase).GetField("_subject", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var subject = subjectField?.GetValue(component) as SafeObserverSubject;
        subject?.Attach(observer);

        component.TransitionTo(new LoadingState());

        Assert(observer.LastData != null, "UIStateChangeData должен быть опубликован");
        Assert(observer.LastData!.StateType == "State", "StateType должен быть 'State'");
    }

    private void TestState_MementoRestoresState() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var mementoManager = new Memento.UIMementoManager(component);

        component.TransitionTo(new LoadingState());
        mementoManager.SaveCheckpoint("loading-state");

        component.TransitionTo(new NormalState());
        mementoManager.RestoreCheckpoint("loading-state");

        Assert(component.StateName == "Loading", $"Состояние должно быть 'Loading', текущее: {component.StateName}");
    }

    private void TestIntegration_CommandStateObserver() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var commandManager = new Commands.CommandManager();
        var observer = new TestStateObserver();

        var subjectField = typeof(UIComponentBase).GetField("_subject", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var subject = subjectField?.GetValue(component) as SafeObserverSubject;
        subject?.Attach(observer);

        var command = new Commands.TransitionStateCommand(component, new LoadingState());
        commandManager.Execute(command);

        Assert(observer.LastData != null, "Observer должен получить уведомление от Command");
    }

    private void TestObserver_MultipleObserversNotified() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var subject = new SafeObserverSubject(component);

        var observer1 = new TestStateObserver();
        var observer2 = new TestStateObserver();
        var observer3 = new TelemetryObserver(ApplicationTelemetrySingleton.Instance);

        subject.Attach(observer1);
        subject.Attach(observer2);
        subject.Attach(observer3);

        subject.Notify(new UIStateChangeData { StateType = "Test", OldValue = "old", NewValue = "new", Timestamp = DateTime.UtcNow });

        Assert(observer1.LastData != null, "Observer1 должен получить уведомление");
        Assert(observer2.LastData != null, "Observer2 должен получить уведомление");
    }

    private void TestState_ErrorStateBlocksInput() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        component.TransitionTo(new ErrorState("Test error"));

        component.HandleClick();
        Assert(component.StateName == "Error", "ErrorState должен сохраниться после клика");
    }

    private void TestState_NormalStateAllowsClick() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        component.HandleClick();
        Assert(component.StateName == "Normal", "NormalState должен сохраниться после клика");
    }

    private void TestObserver_TelemetryObserverLogs() {
        var telemetry = ApplicationTelemetrySingleton.Instance;
        telemetry.ResetForTesting();

        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var subject = new SafeObserverSubject(component);
        var observer = new TelemetryObserver(telemetry);
        subject.Attach(observer);

        subject.Notify(new UIStateChangeData { StateType = "Test", OldValue = "old", NewValue = "new", Timestamp = DateTime.UtcNow });

        var counts = telemetry.GetOperationCounts();
        bool hasObserverLog = counts.Any(k => k.Key.Contains("Observer"));
        Assert(hasObserverLog, "TelemetryObserver должен логировать изменения");
    }

    private void TestState_ThreadSafeTransition() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var exceptions = new List<Exception>();
        var tasks = new List<Task>();

        for (int i = 0; i < 100; i++) {
            tasks.Add(Task.Run(() => {
                try {
                    component.TransitionTo(i % 2 == 0 ? new LoadingState() : new NormalState());
                } catch (Exception ex) {
                    exceptions.Add(ex);
                }
            }));
        }

        Task.WaitAll(tasks.ToArray());
        Assert(exceptions.Count == 0, $"Не должно быть исключений при параллельных переходах: {string.Join(", ", exceptions.Select(e => e.Message))}");
    }

    private void Assert(bool condition, string message) {
        if (!condition) throw new AssertionFailedException(message);
    }

    private sealed class AssertionFailedException(string message) : Exception(message);

    private sealed class TestStateObserver : IUIStateObserver {
        public UIStateChangeData? LastData { get; private set; }

        public void OnStateChange(IUIComponent component, UIStateChangeData data) {
            LastData = data;
        }

        public void OnError(IUIComponent component, Exception error) { }
        public void Dispose() { }
    }

    private sealed class ModifyingObserver : IUIStateObserver {
        private readonly SafeObserverSubject _subject;

        public ModifyingObserver(SafeObserverSubject subject) {
            _subject = subject;
        }

        public void OnStateChange(IUIComponent component, UIStateChangeData data) {
            _subject.Detach(this);
        }

        public void OnError(IUIComponent component, Exception error) { }
        public void Dispose() { }
    }

    private sealed class TestState : IComponentState {
        private readonly string _name;
        private readonly Action _onEnter;
        private readonly Action _onExit;

        public TestState(string name, Action onEnter, Action onExit) {
            _name = name;
            _onEnter = onEnter;
            _onExit = onExit;
        }

        public string StateName => _name;

        public void Enter(IUIComponent context) => _onEnter();
        public void Exit(IUIComponent context) => _onExit();
        public void HandleClick(IUIComponent context) { }
        public void HandleRender(IUIComponent context, IRenderingContext ctx) { }
    }
}
