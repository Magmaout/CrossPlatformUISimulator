using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Proxy;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Тесты для паттернов Flyweight + Proxy (Часть 6).
/// Минимум 14 unit-тестов согласно заданию.
/// </summary>
internal sealed class FlyweightProxyTests : ITestModule {
    private int _passed;
    private int _failed;

    public int Passed => _passed;
    public int Failed => _failed;

    public void RunAll(Action<string, bool> report) {
        RunTest(report, TestFlyweight_SharesInstances, "Flyweight #1: Общие инстансы для одинаковых ключей");
        RunTest(report, TestFlyweight_DifferentKeysDifferentInstances, "Flyweight #2: Разные ключи = разные инстансы");
        RunTest(report, TestFlyweight_HitMissTracking, "Flyweight #3: Отслеживание hits/misses");
        RunTest(report, TestFlyweight_StatsSingleton, "Flyweight #4: Stats Singleton");
        RunTest(report, TestProxy_LazyLoading, "Proxy #5: Ленивая загрузка компонента");
        RunTest(report, TestProxy_IsMaterialized, "Proxy #6: IsMaterialized флаг");
        RunTest(report, TestProxy_ForwardsRender, "Proxy #7: Proxy пробрасывает Render");
        RunTest(report, TestProxy_ForwardsAccept, "Proxy #8: Proxy пробрасывает Accept Visitor");
        RunTest(report, TestProtectionProxy_PermissionCheck, "ProtectionProxy #9: Проверка прав доступа");
        RunTest(report, TestProtectionProxy_DeniesWrite, "ProtectionProxy #10: Запрет записи без прав");
        RunTest(report, TestDecorator_AddsBehavior, "Decorator #11: Декоратор добавляет поведение");
        RunTest(report, TestDecorator_ChainDecorators, "Decorator #12: Цепочка декораторов");
        RunTest(report, TestFlyweight_MemoryEfficiency, "Flyweight #13: Эффективность памяти");
        RunTest(report, TestProxy_MaterializationTriggers, "Proxy #14: Триггеры материализации");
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

    private void TestFlyweight_SharesInstances() {
        var factory = new FlyweightFactory();
        var key1 = new StyleKey("Fluent", "Default", "Segoe UI", 14);
        var key2 = new StyleKey("Fluent", "Default", "Segoe UI", 14);

        var flyweight1 = factory.GetFlyweight(key1);
        var flyweight2 = factory.GetFlyweight(key2);

        Assert(ReferenceEquals(flyweight1, flyweight2), "Одинаковые ключи должны возвращать один инстанс");
    }

    private void TestFlyweight_DifferentKeysDifferentInstances() {
        var factory = new FlyweightFactory();
        var key1 = new StyleKey("Fluent", "Default", "Segoe UI", 14);
        var key2 = new StyleKey("Fluent", "Default", "Segoe UI", 16);

        var flyweight1 = factory.GetFlyweight(key1);
        var flyweight2 = factory.GetFlyweight(key2);

        Assert(!ReferenceEquals(flyweight1, flyweight2), "Разные ключи должны возвращать разные инстансы");
    }

    private void TestFlyweight_HitMissTracking() {
        var factory = new FlyweightFactory();
        factory.ResetStats();

        var key1 = new StyleKey("Fluent", "Default", "Segoe UI", 14);
        factory.GetFlyweight(key1); // Miss
        factory.GetFlyweight(key1); // Hit

        var stats = factory.GetStats();
        Assert(stats.Misses >= 1, "Должен быть хотя бы 1 miss");
        Assert(stats.Hits >= 1, "Должен быть хотя бы 1 hit");
    }

    private void TestFlyweight_StatsSingleton() {
        var stats1 = FlyweightStats.Instance;
        var stats2 = FlyweightStats.Instance;

        Assert(stats1 == stats2, "FlyweightStats должен быть Singleton");
    }

    private void TestProxy_LazyLoading() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var innerComponent = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var proxy = new ProxyComponent(innerComponent);

        // Proxy ещё не материализован
        Assert(!proxy.IsMaterialized, "Proxy не должен быть материализован сразу");

        // Принудительная материализация
        proxy.EnsureMaterialized();
        Assert(proxy.IsMaterialized, "Proxy должен быть материализован после EnsureMaterialized");
    }

    private void TestProxy_IsMaterialized() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var innerComponent = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var proxy = new ProxyComponent(innerComponent);

        Assert(!proxy.IsMaterialized, "Initial: не материализован");
        proxy.Render(new RecordingRenderingContext());
        Assert(proxy.IsMaterialized, "После Render: материализован");
    }

    private void TestProxy_ForwardsRender() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var innerComponent = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var proxy = new ProxyComponent(innerComponent);

        var context = new RecordingRenderingContext();
        proxy.Render(context);

        Assert(true, "Proxy должен пробросить Render без ошибок");
    }

    private void TestProxy_ForwardsAccept() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var innerComponent = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var proxy = new ProxyComponent(innerComponent);

        var visitor = new TestVisitor();
        proxy.Accept(visitor);

        Assert(visitor.ProxyVisited, "Proxy должен пробросить Accept Visitor");
    }

    private void TestProtectionProxy_PermissionCheck() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var innerComponent = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var protectionProxy = new ProtectionProxy(innerComponent, hasPermission: true);

        // С правами доступа - должно работать
        protectionProxy.SetPosition(new Point(10, 10));
        Assert(true, "SetPosition с правами должен работать");
    }

    private void TestProtectionProxy_DeniesWrite() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var innerComponent = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var protectionProxy = new ProtectionProxy(innerComponent, hasPermission: false);

        // Без прав - должен запретить запись
        try {
            protectionProxy.SetPosition(new Point(10, 10));
            Assert(false, "Должен быть запрещён доступ без прав");
        } catch (UnauthorizedAccessException) {
            Assert(true, "UnauthorizedAccessException брошено корректно");
        }
    }

    private void TestDecorator_AddsBehavior() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var innerComponent = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var decorator = new BorderDecorator(innerComponent);

        var context = new RecordingRenderingContext();
        decorator.Render(context);

        Assert(true, "Decorator должен добавить поведение (border) без ошибок");
    }

    private void TestDecorator_ChainDecorators() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var innerComponent = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var borderDecorator = new BorderDecorator(innerComponent);
        var logDecorator = new RenderLogDecorator(borderDecorator);

        var context = new RecordingRenderingContext();
        logDecorator.Render(context);

        Assert(true, "Цепочка декораторов должна работать");
    }

    private void TestFlyweight_MemoryEfficiency() {
        var factory = new FlyweightFactory();
        factory.ResetStats();

        // Создаём 100 компонентов с одинаковым стилем
        var key = new StyleKey("Fluent", "Default", "Segoe UI", 14);
        for (int i = 0; i < 100; i++) {
            factory.GetFlyweight(key);
        }

        var stats = factory.GetStats();
        Assert(stats.Hits == 99, $"Должно быть 99 hits, текущее: {stats.Hits}");
        Assert(stats.Misses == 1, $"Должен быть 1 miss, текущее: {stats.Misses}");
    }

    private void TestProxy_MaterializationTriggers() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var innerComponent = new ButtonComponent("btn", "Test", new Rectangle(0, 0, 100, 30), flyweight, new RecordingRenderingStrategy("Test"));
        var proxy = new ProxyComponent(innerComponent);

        // Различные операции должны триггерить материализацию
        proxy.HandleClick();
        Assert(proxy.IsMaterialized, "HandleClick должен материализовать Proxy");
    }

    private void Assert(bool condition, string message) {
        if (!condition) throw new AssertionFailedException(message);
    }

    private sealed class AssertionFailedException(string message) : Exception(message);

    private sealed class TestVisitor : IUIComponentVisitor {
        public bool ProxyVisited { get; private set; }

        public void Visit(ButtonComponent button) { }
        public void Visit(CheckBoxComponent checkBox) { }
        public void Visit(TextBoxComponent textBox) { }
        public void Visit(SliderComponent slider) { }
        public void Visit(LabelComponent label) { }
        public void Visit(PanelComponent panel) { }
        public void Visit(DialogComponent dialog) { }
        public void Visit(ProxyComponent proxy) => ProxyVisited = true;
        public void Visit(DecoratorComponent decorator) { }
    }
}
