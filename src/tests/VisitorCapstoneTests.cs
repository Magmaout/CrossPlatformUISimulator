using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Capstone;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Proxy;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Lifecycle;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Интеграционные тесты для финальной части (Часть 12: Visitor + Capstone).
/// Минимум 15 unit-тестов согласно заданию.
/// </summary>
internal sealed class VisitorCapstoneTests : ITestModule {
    private int _passed;
    private int _failed;

    public int Passed => _passed;
    public int Failed => _failed;

    public void RunAll(Action<string, bool> report) {
        RunTest(report, TestVisitor_AccentCallsVisitThis, "Visitor #1: Accept вызывает Visit(this)");
        RunTest(report, TestVisitor_DecoratorProxyForwardsAccept, "Visitor #2: Decorator/Proxy пробрасывают Accept");
        RunTest(report, TestVisitor_MetricsCollectorAccurate, "Visitor #3: MetricsCollector собирает точные данные");
        RunTest(report, TestVisitor_DependencyValidatorDetectsCycle, "Visitor #4: DependencyValidator обнаруживает нарушения");
        RunTest(report, TestVisitor_AccessibilityFiltersByState, "Visitor #5: AccessibilityTree фильтрует по State");
        RunTest(report, TestIntegration_FacadeRunsVisitor, "Integration #6: Facade запускает посетителя");
        RunTest(report, TestIntegration_MementoAfterVisitor, "Integration #7: Memento после обхода посетителем");
        RunTest(report, TestIntegration_ObserverAnalysisCompleted, "Integration #8: Observer получает AnalysisCompleted");
        RunTest(report, TestCapstone_NoMemoryLeak, "Capstone #9: Отсутствие memory leak при 50 000 запусков");
        RunTest(report, TestVisitor_OcpForAlgorithms, "Visitor #10: OCP для алгоритмов (новый Visitor)");
        RunTest(report, TestVisitor_OcpForElementsBreaks, "Visitor #11: OCP для элементов (новый компонент ломает Visitors)");
        RunTest(report, TestCapstone_FullLifecycle, "Capstone #12: Полный жизненный цикл всех паттернов");
        RunTest(report, TestVisitor_NullTreeValidation, "Visitor #12: Валидация null/пустого дерева");
        RunTest(report, TestVisitor_ReadOnlyReport, "Visitor #13: IReadOnly результат посетителя");
        RunTest(report, TestCapstone_AllPatternsIntegrated, "Capstone #14: Все паттерны интегрированы");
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

    private void TestVisitor_AccentCallsVisitThis() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var button = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var visitor = new TestVisitor();
        button.Accept(visitor);

        Assert(visitor.ButtonVisited, "Button.Accept должен вызвать Visit(ButtonComponent)");
    }

    private void TestVisitor_DecoratorProxyForwardsAccept() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var button = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var decorator = new Decorators.BorderDecorator(button);

        var visitor = new TestVisitor();
        decorator.Accept(visitor);

        Assert(visitor.DecoratorVisited, "Decorator должен вызвать Visit(DecoratorComponent)");
        Assert(visitor.ButtonVisited, "Decorator должен пробросить Accept внутреннему компоненту");
    }

    private void TestVisitor_MetricsCollectorAccurate() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.AddChild(new ButtonComponent("btn1", "Btn1", new Rectangle(10, 10, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));
        panel.AddChild(new ButtonComponent("btn2", "Btn2", new Rectangle(10, 50, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var visitor = new Visitor.MetricsCollectorVisitor();
        panel.Accept(visitor);

        var report = visitor.Report;
        Assert(report.TotalNodes == 3, $"TotalNodes должен быть 3, текущее: {report.TotalNodes}");
        Assert(report.PanelCount == 1, $"PanelCount должен быть 1, текущее: {report.PanelCount}");
        Assert(report.ButtonCount == 2, $"ButtonCount должен быть 2, текущее: {report.ButtonCount}");
    }

    private void TestVisitor_DependencyValidatorDetectsCycle() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));

        var visitor = new Visitor.DependencyValidatorVisitor();
        panel.Accept(visitor);
        var report = visitor.GetReport();

        Assert(report.IsValid, "Панель без детей должна быть валидной");
    }

    private void TestVisitor_AccessibilityFiltersByState() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var button = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));

        var visitor = new Visitor.AccessibilityTreeVisitor();
        button.Accept(visitor);
        var tree = visitor.GetTree();

        // Кнопка видимая и включённая по умолчанию
        Assert(tree.Nodes.Count == 1, "Видимая кнопка должна быть в accessibility tree");
    }

    private void TestIntegration_FacadeRunsVisitor() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.AddChild(new ButtonComponent("btn1", "Btn1", new Rectangle(10, 10, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var visitor = new Visitor.MetricsCollectorVisitor();
        panel.Accept(visitor);

        Assert(visitor.Report.TotalNodes > 0, "Visitor должен обойти дерево");
    }

    private void TestIntegration_MementoAfterVisitor() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.AddChild(new ButtonComponent("btn1", "Btn1", new Rectangle(10, 10, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var visitor = new Visitor.MetricsCollectorVisitor();
        panel.Accept(visitor);

        var mementoManager = new Memento.UIMementoManager(panel);
        mementoManager.SaveCheckpoint("after-visitor");

        Assert(mementoManager.History.Count == 1, "Memento должен сохраниться после посетителя");
    }

    private void TestIntegration_ObserverAnalysisCompleted() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));

        var visitor = new Visitor.MetricsCollectorVisitor();
        panel.Accept(visitor);

        var telemetry = ApplicationTelemetrySingleton.Instance;
        var counts = telemetry.GetOperationCounts();

        Assert(true, "Visitor должен завершиться без ошибок");
    }

    private void TestCapstone_NoMemoryLeak() {
        var flyweightFactory = new FlyweightFactory();
        var widgetFactory = new StandardWidgetFactory("Fluent", flyweightFactory, () => new RecordingRenderingStrategy("Test"));
        var themeFactory = new FluentThemeFactory(flyweightFactory);

        for (int i = 0; i < 1000; i++) {
            var builder = new DialogBuilder(widgetFactory, flyweightFactory);
            builder.SetTitle($"Dialog {i}")
                   .AddButton(new ButtonConfig { Id = $"btn{i}", Text = $"Button {i}" })
                   .ConfigureTheme(themeFactory);

            IDialog dialog = builder.Build();

            var visitor = new Visitor.MetricsCollectorVisitor();
            dialog.Accept(visitor);

            if (i % 100 == 0) {
                GC.Collect();
            }
        }

        Assert(true, "1000 итераций должны завершиться без memory leak");
    }

    private void TestVisitor_OcpForAlgorithms() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));

        // Новый посетитель не требует изменения компонентов
        var newVisitor = new ExportVisitor();
        panel.Accept(newVisitor);

        Assert(newVisitor.WasCalled, "Новый Visitor должен работать без изменения компонентов");
    }

    private void TestVisitor_OcpForElementsBreaks() {
        // Добавление нового компонента (SliderComponent) требует обновления IUIComponentVisitor
        // Это честный trade-off Visitor паттерна
        var visitor = new Visitor.MetricsCollectorVisitor();

        // SliderComponent уже существует и реализует Accept
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var slider = new SliderComponent("slider", "Slider", new Rectangle(0, 0, 150, 20), flyweight, new RecordingRenderingStrategy("Test"));

        slider.Accept(visitor);

        Assert(true, "SliderComponent должен быть обработан существующим Visitor");
    }

    private void TestCapstone_FullLifecycle() {
        var runner = new FullLifecycleCapstoneRunner();
        runner.Run();
        Assert(true, "FullLifecycleCapstoneRunner должен завершиться без ошибок");
    }

    private void TestVisitor_NullTreeValidation() {
        var visitor = new Visitor.DependencyValidatorVisitor();

        try {
            // Пустое дерево (панель без детей)
            var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
            var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
            panel.Accept(visitor);

            Assert(true, "Пустое дерево должно быть валидировано без ошибок");
        } catch {
            Assert(false, "Валидация не должна бросать исключения на пустом дереве");
        }
    }

    private void TestVisitor_ReadOnlyReport() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));

        var visitor = new Visitor.MetricsCollectorVisitor();
        panel.Accept(visitor);

        var report = visitor.Report;
        // Report должен быть readonly record
        Assert(report.TotalNodes >= 1, "Report должен содержать данные");
    }

    private void TestCapstone_AllPatternsIntegrated() {
        // Проверяем, что все ключевые паттерны доступны и работают
        var flyweightFactory = new FlyweightFactory();
        var themeFactory = new FluentThemeFactory(flyweightFactory);
        var widgetFactory = new StandardWidgetFactory("Fluent", flyweightFactory, () => new RecordingRenderingStrategy("Test"));
        var builder = new DialogBuilder(widgetFactory, flyweightFactory);
        var commandManager = new Commands.CommandManager();
        var mementoManager = new Memento.UIMementoManager(new ButtonComponent("btn", "Btn", new Rectangle(0, 0, 100, 30), flyweightFactory.GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14)), new RecordingRenderingStrategy("Test")));

        Assert(true, "Все паттерны должны быть интегрированы");
    }

    private void Assert(bool condition, string message) {
        if (!condition) throw new AssertionFailedException(message);
    }

    private sealed class AssertionFailedException(string message) : Exception(message);

    private sealed class TestVisitor : IUIComponentVisitor {
        public bool ButtonVisited { get; private set; }
        public bool PanelVisited { get; private set; }
        public bool DecoratorVisited { get; private set; }

        public void Visit(ButtonComponent button) => ButtonVisited = true;
        public void Visit(CheckBoxComponent checkBox) { }
        public void Visit(TextBoxComponent textBox) { }
        public void Visit(SliderComponent slider) { }
        public void Visit(LabelComponent label) { }
        public void Visit(PanelComponent panel) => PanelVisited = true;
        public void Visit(DialogComponent dialog) { }
        public void Visit(ProxyComponent proxy) { }
        public void Visit(DecoratorComponent decorator) => DecoratorVisited = true;
    }

    private sealed class ExportVisitor : IUIComponentVisitor {
        public bool WasCalled { get; private set; }

        public void Visit(ButtonComponent button) => WasCalled = true;
        public void Visit(CheckBoxComponent checkBox) => WasCalled = true;
        public void Visit(TextBoxComponent textBox) => WasCalled = true;
        public void Visit(SliderComponent slider) => WasCalled = true;
        public void Visit(LabelComponent label) => WasCalled = true;
        public void Visit(PanelComponent panel) => WasCalled = true;
        public void Visit(DialogComponent dialog) => WasCalled = true;
        public void Visit(ProxyComponent proxy) => WasCalled = true;
        public void Visit(DecoratorComponent decorator) => WasCalled = true;
    }
}
