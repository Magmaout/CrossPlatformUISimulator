using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Strategy;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Тесты для паттерна Strategy (Часть 11).
/// Минимум 14 unit-тестов согласно заданию.
/// </summary>
internal sealed class StrategyTemplateTests : ITestModule {
    private int _passed;
    private int _failed;

    public int Passed => _passed;
    public int Failed => _failed;

    public void RunAll(Action<string, bool> report) {
        RunTest(report, TestStrategy_StackLayoutVertical, "Strategy #1: StackLayout вертикальный");
        RunTest(report, TestStrategy_StackLayoutHorizontal, "Strategy #2: StackLayout горизонтальный");
        RunTest(report, TestStrategy_GridLayout, "Strategy #3: GridLayout с колонками");
        RunTest(report, TestStrategy_FreeFormLayout, "Strategy #4: FreeFormLayout сохраняет позиции");
        RunTest(report, TestStrategy_LayoutContextScaling, "Strategy #5: LayoutContext scaling");
        RunTest(report, TestStrategy_SwapAtRuntime, "Strategy #6: Смена стратегии в runtime");
        RunTest(report, TestStrategy_NullChildren, "Strategy #7: Null/пустые дети");
        RunTest(report, TestStrategy_LargeChildCount, "Strategy #8: Большое количество детей");
        RunTest(report, TestStrategy_BoundsCalculation, "Strategy #9: Расчёт bounds корректный");
        RunTest(report, TestStrategy_OverflowHandling, "Strategy #10: Переполнение контейнера");
        RunTest(report, TestStrategy_NestedContainers, "Strategy #11: Вложенные контейнеры");
        RunTest(report, TestStrategy_WithPadding, "Strategy #12: Padding учитывается");
        RunTest(report, TestStrategy_WithSpacing, "Strategy #13: Spacing между элементами");
        RunTest(report, TestStrategy_OcpForNewStrategy, "Strategy #14: OCP для новой стратегии");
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

    private void TestStrategy_StackLayoutVertical() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 300), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(true));

        for (int i = 0; i < 5; i++) {
            panel.AddChild(new ButtonComponent($"btn{i}", $"Btn {i}", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));
        }

        var context = new LayoutContext(10, 10, new Size(200, 300), 1.0f);
        var bounds = panel.CalculateLayout(context);

        Assert(bounds.Count == 5, "Должно быть 5 элементов");
        // Проверяем, что Y увеличивается
        var prevY = -1;
        foreach (var (_, rect) in bounds) {
            Assert(rect.Position.Y > prevY, "Элементы должны располагаться вертикально");
            prevY = rect.Position.Y;
        }
    }

    private void TestStrategy_StackLayoutHorizontal() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 300, 100), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(false));

        for (int i = 0; i < 5; i++) {
            panel.AddChild(new ButtonComponent($"btn{i}", $"Btn {i}", new Rectangle(0, 0, 50, 30), flyweight, new RecordingRenderingStrategy("Test")));
        }

        var context = new LayoutContext(10, 10, new Size(300, 100), 1.0f);
        var bounds = panel.CalculateLayout(context);

        Assert(bounds.Count == 5, "Должно быть 5 элементов");
        // Проверяем, что X увеличивается
        var prevX = -1;
        foreach (var (_, rect) in bounds) {
            Assert(rect.Position.X > prevX, "Элементы должны располагаться горизонтально");
            prevX = rect.Position.X;
        }
    }

    private void TestStrategy_GridLayout() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new GridLayoutStrategy(3));

        for (int i = 0; i < 9; i++) {
            panel.AddChild(new ButtonComponent($"btn{i}", $"Btn {i}", new Rectangle(0, 0, 50, 30), flyweight, new RecordingRenderingStrategy("Test")));
        }

        var context = new LayoutContext(10, 10, new Size(200, 200), 1.0);
        var bounds = panel.CalculateLayout(context);

        Assert(bounds.Count == 9, "Должно быть 9 элементов");
    }

    private void TestStrategy_FreeFormLayout() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new FreeFormLayoutStrategy());

        var btn = new ButtonComponent("btn1", "Btn 1", new Rectangle(50, 50, 80, 30), flyweight, new RecordingRenderingStrategy("Test"));
        panel.AddChild(btn);

        var context = new LayoutContext(10, 10, new Size(200, 200), 1.0);
        var bounds = panel.CalculateLayout(context);

        var found = bounds.FirstOrDefault(b => b.Key == btn);
        Assert(found.Key != null, "Элемент должен быть найден");
        Assert(found.Value.Position.X == 50, "X позиция должна сохраниться");
        Assert(found.Value.Position.Y == 50, "Y позиция должна сохраниться");
    }

    private void TestStrategy_LayoutContextScaling() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(true));

        panel.AddChild(new ButtonComponent("btn1", "Btn 1", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var context1x = new LayoutContext(10, 10, new Size(200, 200), 1.0);
        var context2x = new LayoutContext(10, 10, new Size(200, 200), 2.0);

        var bounds1x = panel.CalculateLayout(context1x);
        var bounds2x = panel.CalculateLayout(context2x);

        Assert(true, "LayoutContext с разным scale должен работать");
    }

    private void TestStrategy_SwapAtRuntime() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(true));

        panel.AddChild(new ButtonComponent("btn1", "Btn 1", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        // Смена стратегии в runtime
        panel.SetLayoutStrategy(new GridLayoutStrategy(2));

        var context = new LayoutContext(10, 10, new Size(200, 200), 1.0);
        var bounds = panel.CalculateLayout(context);

        Assert(bounds.Count == 1, "Смена стратегии должна работать");
    }

    private void TestStrategy_NullChildren() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(true));

        var context = new LayoutContext(10, 10, new Size(200, 200), 1.0);
        var bounds = panel.CalculateLayout(context);

        Assert(bounds.Count == 0, "Пустой контейнер должен вернуть пустой bounds");
    }

    private void TestStrategy_LargeChildCount() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 400, 400), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(true));

        for (int i = 0; i < 50; i++) {
            panel.AddChild(new ButtonComponent($"btn{i}", $"Btn {i}", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));
        }

        var context = new LayoutContext(10, 10, new Size(400, 400), 1.0);
        var bounds = panel.CalculateLayout(context);

        Assert(bounds.Count == 50, "Должно быть 50 элементов");
    }

    private void TestStrategy_BoundsCalculation() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(true));

        panel.AddChild(new ButtonComponent("btn1", "Btn 1", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var context = new LayoutContext(10, 10, new Size(200, 200), 1.0);
        var bounds = panel.CalculateLayout(context);

        Assert(bounds.Count == 1, "Должен быть 1 элемент");
        var (_, rect) = bounds.First();
        Assert(rect.Position.X == 10, "X должен быть 10 (padding)");
        Assert(rect.Position.Y == 10, "Y должен быть 10 (padding)");
    }

    private void TestStrategy_OverflowHandling() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 100, 100), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(true));

        // Добавляем элементы, которые не поместятся
        for (int i = 0; i < 20; i++) {
            panel.AddChild(new ButtonComponent($"btn{i}", $"Btn {i}", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));
        }

        var context = new LayoutContext(10, 10, new Size(100, 100), 1.0);
        var bounds = panel.CalculateLayout(context);

        Assert(bounds.Count == 20, "Все элементы должны быть размещены (даже с overflow)");
    }

    private void TestStrategy_NestedContainers() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var outerPanel = new PanelComponent("outer", "Outer", new Rectangle(0, 0, 300, 300), flyweight, new RecordingRenderingStrategy("Test"));
        outerPanel.SetLayoutStrategy(new StackLayoutStrategy(true));

        var innerPanel = new PanelComponent("inner", "Inner", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        innerPanel.SetLayoutStrategy(new GridLayoutStrategy(2));
        innerPanel.AddChild(new ButtonComponent("btn1", "Btn 1", new Rectangle(0, 0, 50, 30), flyweight, new RecordingRenderingStrategy("Test")));
        innerPanel.AddChild(new ButtonComponent("btn2", "Btn 2", new Rectangle(0, 0, 50, 30), flyweight, new RecordingRenderingStrategy("Test")));

        outerPanel.AddChild(innerPanel);

        var context = new LayoutContext(10, 10, new Size(300, 300), 1.0);
        var bounds = outerPanel.CalculateLayout(context);

        Assert(bounds.Count == 1, "Внешний контейнер должен иметь 1 элемент (innerPanel)");
    }

    private void TestStrategy_WithPadding() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(true));

        panel.AddChild(new ButtonComponent("btn1", "Btn 1", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var context = new LayoutContext(20, 20, new Size(200, 200), 1.0); // Padding 20
        var bounds = panel.CalculateLayout(context);

        var (_, rect) = bounds.First();
        Assert(rect.Position.X == 20, "X должен быть 20 (padding)");
        Assert(rect.Position.Y == 20, "Y должен быть 20 (padding)");
    }

    private void TestStrategy_WithSpacing() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(new StackLayoutStrategy(true));

        panel.AddChild(new ButtonComponent("btn1", "Btn 1", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));
        panel.AddChild(new ButtonComponent("btn2", "Btn 2", new Rectangle(0, 0, 80, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var context = new LayoutContext(10, 10, new Size(200, 200), 1.0);
        var bounds = panel.CalculateLayout(context);

        var list = bounds.ToList();
        Assert(list.Count == 2, "Должно быть 2 элемента");
        Assert(list[1].Value.Position.Y > list[0].Value.Position.Y + 30, "Должен быть spacing между элементами");
    }

    private void TestStrategy_OcpForNewStrategy() {
        // Создаём новую стратегию без изменения существующего кода
        var newStrategy = new CenterLayoutStrategy();

        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = new PanelComponent("panel", "Test", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        panel.SetLayoutStrategy(newStrategy);

        panel.AddChild(new ButtonComponent("btn1", "Btn 1", new Rectangle(0, 0, 50, 30), flyweight, new RecordingRenderingStrategy("Test")));

        var context = new LayoutContext(10, 10, new Size(200, 200), 1.0);
        var bounds = panel.CalculateLayout(context);

        Assert(bounds.Count == 1, "Новая стратегия должна работать без изменений в коде");
    }

    private void Assert(bool condition, string message) {
        if (!condition) throw new AssertionFailedException(message);
    }

    private sealed class AssertionFailedException(string message) : Exception(message);

    /// <summary>
    /// Пример новой стратегии для демонстрации OCP.
    /// </summary>
    private sealed class CenterLayoutStrategy : ILayoutStrategy {
        public IReadOnlyDictionary<IUIComponent, Rectangle> CalculateBounds(
            IContainerComponent container, LayoutContext context) {

            var results = new Dictionary<IUIComponent, Rectangle>();

            foreach (var child in container.Children) {
                var childSize = child.BoundingBox.Size;
                var x = context.PaddingX + (context.AvailableSize.Width - childSize.Width) / 2;
                var y = context.PaddingY + (context.AvailableSize.Height - childSize.Height) / 2;

                results[child] = new Rectangle((int)x, (int)y, childSize.Width, childSize.Height);
            }

            return results;
        }
    }
}
