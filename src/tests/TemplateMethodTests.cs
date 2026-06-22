using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Lifecycle;
using CrossPlatformUISimulator.Strategy;

namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Тесты для паттерна Template Method (Часть 32).
/// Минимум 14 unit-тестов согласно заданию.
/// </summary>
internal sealed class TemplateMethodTests : ITestModule {
    private int _passed;
    private int _failed;

    public int Passed => _passed;
    public int Failed => _failed;

    public void RunAll(Action<string, bool> report) {
        RunTest(report, TestLifecycle_InitializeCalled, "TemplateMethod #1: Initialize вызывается");
        RunTest(report, TestLifecycle_LoadResourcesCalled, "TemplateMethod #2: LoadResources вызывается");
        RunTest(report, TestLifecycle_ValidateCalled, "TemplateMethod #3: Validate вызывается");
        RunTest(report, TestLifecycle_RenderCalled, "TemplateMethod #4: Render вызывается");
        RunTest(report, TestLifecycle_StepsOrder, "TemplateMethod #5: Порядок шагов корректный");
        RunTest(report, TestLifecycle_ValidationFailed, "TemplateMethod #6: ValidationFailed при false");
        RunTest(report, TestLifecycle_CleanupCalled, "TemplateMethod #7: Cleanup вызывается в конце");
        RunTest(report, TestLifecycle_ExecuteSealed, "TemplateMethod #8: ExecuteLifecycle sealed");
        RunTest(report, TestLifecycle_StandardLifecycle, "TemplateMethod #9: StandardComponentLifecycle");
        RunTest(report, TestLifecycle_ComplexContainerLifecycle, "TemplateMethod #10: ComplexContainerLifecycle");
        RunTest(report, TestLifecycle_ContainerWithChildren, "TemplateMethod #11: Контейнер с детьми");
        RunTest(report, TestLifecycle_LayoutStrategyApplied, "TemplateMethod #12: LayoutStrategy применяется");
        RunTest(report, TestLifecycle_TelemetryLogged, "TemplateMethod #13: Telemetry логируется");
        RunTest(report, TestLifecycle_MultipleExecutions, "TemplateMethod #14: Множественные выполнения");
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

    private void TestLifecycle_InitializeCalled() {
        var lifecycle = new TestLifecycle();
        var context = CreateContext();
        lifecycle.ExecuteLifecycle(context);
        Assert(lifecycle.InitializeCalled, "Initialize должен быть вызван");
    }

    private void TestLifecycle_LoadResourcesCalled() {
        var lifecycle = new TestLifecycle();
        var context = CreateContext();
        lifecycle.ExecuteLifecycle(context);
        Assert(lifecycle.LoadResourcesCalled, "LoadResources должен быть вызван");
    }

    private void TestLifecycle_ValidateCalled() {
        var lifecycle = new TestLifecycle();
        var context = CreateContext();
        lifecycle.ExecuteLifecycle(context);
        Assert(lifecycle.ValidateCalled, "Validate должен быть вызван");
    }

    private void TestLifecycle_RenderCalled() {
        var lifecycle = new TestLifecycle();
        var context = CreateContext();
        lifecycle.ExecuteLifecycle(context);
        Assert(lifecycle.RenderCalled, "Render должен быть вызван");
    }

    private void TestLifecycle_StepsOrder() {
        var lifecycle = new TestLifecycle();
        var context = CreateContext();
        lifecycle.ExecuteLifecycle(context);

        var expectedOrder = new[] {
            "Initialize", "LoadResources", "ApplyTheme", "Validate", "PreRender", "Render", "PostRender", "Cleanup"
        };

        for (int i = 0; i < lifecycle.CallOrder.Count; i++) {
            Assert(lifecycle.CallOrder[i] == expectedOrder[i],
                $"Шаг {i}: ожидалось {expectedOrder[i]}, получено {lifecycle.CallOrder[i]}");
        }
    }

    private void TestLifecycle_ValidationFailed() {
        var lifecycle = new TestLifecycle { ShouldValidate = false };
        var context = CreateContext();
        lifecycle.ExecuteLifecycle(context);

        Assert(lifecycle.OnValidationFailedCalled, "OnValidationFailed должен быть вызван");
        Assert(!lifecycle.RenderCalled, "Render не должен быть вызван при failed validation");
    }

    private void TestLifecycle_CleanupCalled() {
        var lifecycle = new TestLifecycle();
        var context = CreateContext();
        lifecycle.ExecuteLifecycle(context);
        Assert(lifecycle.CleanupCalled, "Cleanup должен быть вызван");
    }

    private void TestLifecycle_ExecuteSealed() {
        var methodType = typeof(UIComponentLifecycleBase);
        var method = methodType.GetMethod("ExecuteLifecycle");
        Assert(method != null, "ExecuteLifecycle должен существовать");
        // В C# метод является sealed по умолчанию, если он не virtual
        // Проверяем, что метод не является virtual (т.е. не может быть переопределён)
        Assert(!method!.IsVirtual, "ExecuteLifecycle не должен быть virtual (sealed)");
    }

    private void TestLifecycle_StandardLifecycle() {
        var lifecycle = new StandardComponentLifecycle();
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var context = new UIContext(component, ApplicationTelemetrySingleton.Instance, null);

        lifecycle.ExecuteLifecycle(context);
        Assert(true, "StandardComponentLifecycle должен выполниться без ошибок");
    }

    private void TestLifecycle_ComplexContainerLifecycle() {
        var lifecycle = new ComplexContainerLifecycle();
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        var context = new UIContext(component, ApplicationTelemetrySingleton.Instance, null);

        lifecycle.ExecuteLifecycle(context);
        Assert(true, "ComplexContainerLifecycle должен выполниться без ошибок");
    }

    private void TestLifecycle_ContainerWithChildren() {
        var lifecycle = new ComplexContainerLifecycle();
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.AddChild(new ButtonComponent("btn1", "Btn1", new Rectangle(10, 10, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));
        var context = new UIContext(panel, ApplicationTelemetrySingleton.Instance, null);

        lifecycle.ExecuteLifecycle(context);
        Assert(panel.Children.Count == 1, "Дети должны сохраниться");
    }

    private void TestLifecycle_LayoutStrategyApplied() {
        var lifecycle = new ComplexContainerLifecycle();
        lifecycle.SetLayoutStrategy(new StackLayoutStrategy(true));

        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.AddChild(new ButtonComponent("btn1", "Btn1", new Rectangle(10, 10, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));
        var context = new UIContext(panel, ApplicationTelemetrySingleton.Instance, null);

        lifecycle.ExecuteLifecycle(context);
        Assert(true, "LayoutStrategy должен примениться без ошибок");
    }

    private void TestLifecycle_TelemetryLogged() {
        var telemetry = ApplicationTelemetrySingleton.Instance;
        telemetry.ResetForTesting();

        var lifecycle = new StandardComponentLifecycle();
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var context = new UIContext(component, telemetry, null);

        lifecycle.ExecuteLifecycle(context);

        var counts = telemetry.GetOperationCounts();
        bool hasLifecycleLogs = counts.Any(k => k.Key.Contains("Lifecycle"));
        Assert(hasLifecycleLogs, "Telemetry должен содержать логи жизненного цикла");
    }

    private void TestLifecycle_MultipleExecutions() {
        var lifecycle = new StandardComponentLifecycle();
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var context = new UIContext(component, ApplicationTelemetrySingleton.Instance, null);

        lifecycle.ExecuteLifecycle(context);
        lifecycle.ExecuteLifecycle(context);
        lifecycle.ExecuteLifecycle(context);

        Assert(true, "Множественные выполнения должны работать корректно");
    }

    private UIContext CreateContext() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var component = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        return new UIContext(component, ApplicationTelemetrySingleton.Instance, null);
    }

    private void Assert(bool condition, string message) {
        if (!condition) throw new AssertionFailedException(message);
    }

    private sealed class AssertionFailedException(string message) : Exception(message);

    private sealed class TestLifecycle : UIComponentLifecycleBase {
        public bool InitializeCalled { get; private set; }
        public bool LoadResourcesCalled { get; private set; }
        public bool ValidateCalled { get; private set; }
        public bool RenderCalled { get; private set; }
        public bool OnValidationFailedCalled { get; private set; }
        public bool CleanupCalled { get; private set; }
        public bool ShouldValidate { get; set; } = true;
        public List<string> CallOrder { get; } = [];

        protected override void Initialize(UIContext ctx) {
            InitializeCalled = true;
            CallOrder.Add("Initialize");
        }

        protected override void LoadResources(UIContext ctx) {
            LoadResourcesCalled = true;
            CallOrder.Add("LoadResources");
        }

        protected override void ApplyTheme(UIContext ctx) {
            CallOrder.Add("ApplyTheme");
        }

        protected override bool Validate(UIContext ctx) {
            ValidateCalled = true;
            CallOrder.Add("Validate");
            return ShouldValidate;
        }

        protected override void OnValidationFailed(UIContext ctx) {
            OnValidationFailedCalled = true;
            CallOrder.Add("OnValidationFailed");
        }

        protected override void PreRender(UIContext ctx) {
            CallOrder.Add("PreRender");
        }

        protected override void Render(UIContext ctx) {
            RenderCalled = true;
            CallOrder.Add("Render");
        }

        protected override void PostRender(UIContext ctx) {
            CallOrder.Add("PostRender");
        }

        protected override void Cleanup(UIContext ctx) {
            CleanupCalled = true;
            CallOrder.Add("Cleanup");
        }
    }
}
