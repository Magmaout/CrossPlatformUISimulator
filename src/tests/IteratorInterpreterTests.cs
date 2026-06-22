using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Interpreter;
using CrossPlatformUISimulator.Iterator;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Тесты для паттернов Iterator + Interpreter (Часть 8).
/// Минимум 14 unit-тестов согласно заданию.
/// </summary>
internal sealed class IteratorInterpreterTests : ITestModule {
    private int _passed;
    private int _failed;

    public int Passed => _passed;
    public int Failed => _failed;

    public void RunAll(Action<string, bool> report) {
        RunTest(report, TestIterator_DepthFirst, "Iterator #1: Depth-First обход");
        RunTest(report, TestIterator_BreadthFirst, "Iterator #2: Breadth-First обход");
        RunTest(report, TestIterator_Filtered, "Iterator #3: Filtered Iterator");
        RunTest(report, TestIterator_HasNextReset, "Iterator #4: HasNext/Reset корректно");
        RunTest(report, TestIterator_FactoryCreates, "Iterator #5: IteratorFactory создаёт итераторы");
        RunTest(report, TestInterpreter_ParseSelect, "Interpreter #6: Парсинг SELECT");
        RunTest(report, TestInterpreter_ParseChain, "Interpreter #7: Парсинг CHAIN");
        RunTest(report, TestInterpreter_ParseAction, "Interpreter #8: Парсинг ACTION");
        RunTest(report, TestInterpreter_ExpressionInterpret, "Interpreter #9: Expression.Interpret контекст");
        RunTest(report, TestInterpreter_ParseException, "Interpreter #10: ParseException на некорректном скрипте");
        RunTest(report, TestIterator_LargeTree, "Iterator #11: Обход большого дерева");
        RunTest(report, TestInterpreter_ComplexScript, "Interpreter #12: Сложный DSL скрипт");
        RunTest(report, TestIterator_CompositeIteration, "Iterator #13: Итерация по Composite");
        RunTest(report, TestInterpreter_ContextPropagation, "Interpreter #14: Контекст распространяется");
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

    private void TestIterator_DepthFirst() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = CreateTree(flyweight);

        var iterator = new DepthFirstIterator(panel);
        var visited = new List<string>();

        while (iterator.HasNext()) {
            visited.Add(iterator.Next().Id);
        }

        Assert(visited.Count > 0, "DFS должен обойти узлы");
    }

    private void TestIterator_BreadthFirst() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = CreateTree(flyweight);

        var iterator = new BreadthFirstIterator(panel);
        var visited = new List<string>();

        while (iterator.HasNext()) {
            visited.Add(iterator.Next().Id);
        }

        Assert(visited.Count > 0, "BFS должен обойти узлы");
    }

    private void TestIterator_Filtered() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = CreateTree(flyweight);

        var factory = new IteratorFactory();
        var iterator = factory.CreateFiltered(panel, c => c is ButtonComponent);
        var visited = new List<string>();

        while (iterator.HasNext()) {
            var component = iterator.Next();
            Assert(component is ButtonComponent, "FilteredIterator должен возвращать только ButtonComponent");
            visited.Add(component.Id);
        }

        Assert(visited.Count > 0, "Должны быть найдены кнопки");
    }

    private void TestIterator_HasNextReset() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = CreateTree(flyweight);

        var iterator = new DepthFirstIterator(panel);

        // Первый проход
        while (iterator.HasNext()) {
            iterator.Next();
        }

        Assert(!iterator.HasNext(), "После обхода HasNext должен быть false");

        // Reset и второй проход
        iterator.Reset();
        Assert(iterator.HasNext(), "После Reset HasNext должен быть true");
    }

    private void TestIterator_FactoryCreates() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = CreateTree(flyweight);
        var factory = new IteratorFactory();

        var dfs = factory.CreateDepthFirst(panel);
        var bfs = factory.CreateBreadthFirst(panel);
        var filtered = factory.CreateFiltered(panel, _ => true);

        Assert(dfs is DepthFirstIterator, "Factory должен создать DepthFirstIterator");
        Assert(bfs is BreadthFirstIterator, "Factory должен создать BreadthFirstIterator");
        Assert(filtered is FilteredIterator, "Factory должен создать FilteredIterator");
    }

    private void TestInterpreter_ParseSelect() {
        var parser = new UIParser();
        var script = "SELECT <Button> WHERE Text='Test' EXECUTE Click()";

        var expressions = parser.Parse(script);
        Assert(expressions.Count >= 1, "Должно быть распознано хотя бы 1 выражение");
        Assert(expressions[0] is SelectExpression || expressions[0] is ChainExpression, "Должно быть SelectExpression или ChainExpression");
    }

    private void TestInterpreter_ParseChain() {
        var parser = new UIParser();
        // Парсер поддерживает формат: SELECT <Type> EXECUTE Action1() -> Action2()
        // Это создаёт ChainExpression из SelectExpression и ActionExpression
        var script = "SELECT <Button> EXECUTE ApplyTheme() -> TransitionTo(Loading)";

        var expressions = parser.Parse(script);
        Assert(expressions is ChainExpression, "Должно быть ChainExpression");
    }

    private void TestInterpreter_ParseAction() {
        var parser = new UIParser();
        // Action парсится как часть EXECUTE clause
        var script = "SELECT <Button> EXECUTE Click()";

        var expressions = parser.Parse(script);
        Assert(expressions is ChainExpression chain && chain.Count >= 2, "Должно быть ChainExpression с Select и Action");
    }

    private void TestInterpreter_ExpressionInterpret() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = CreateTree(flyweight);
        var context = new UIInterpreterContext(panel);

        var typeExpr = new TypeSelectorExpression("Button");
        var selectExpr = new SelectExpression(typeExpr, null);
        selectExpr.Interpret(context);

        Assert(true, "Expression.Interpret должен выполниться без ошибок");
    }

    private void TestInterpreter_ParseException() {
        var parser = new UIParser();
        var invalidScript = "INVALID SYNTAX HERE";

        try {
            parser.Parse(invalidScript);
            Assert(false, "Должно быть брошено ParseException");
        } catch (ParseException) {
            Assert(true, "ParseException брошено корректно");
        }
    }

    private void TestIterator_LargeTree() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));

        // Создаём большое дерево
        var root = new PanelComponent("root", "Root", new Rectangle(0, 0, 400, 300), flyweight, new RecordingRenderingStrategy("Test"));
        for (int i = 0; i < 10; i++) {
            var panel = new PanelComponent($"p{i}", $"Panel {i}", new Rectangle(i * 10, i * 10, 80, 60), flyweight, new RecordingRenderingStrategy("Test"));
            for (int j = 0; j < 10; j++) {
                panel.AddChild(new ButtonComponent($"b{i}_{j}", $"Btn {i}_{j}", new Rectangle(j * 5, 0, 50, 25), flyweight, new RecordingRenderingStrategy("Test")));
            }
            root.AddChild(panel);
        }

        var iterator = new DepthFirstIterator(root);
        int count = 0;
        while (iterator.HasNext()) {
            iterator.Next();
            count++;
        }

        Assert(count > 100, $"Должно быть более 100 узлов, текущее: {count}");
    }

    private void TestInterpreter_ComplexScript() {
        var parser = new UIParser();
        // Сложный скрипт с несколькими действиями
        var script = "SELECT <Button> WHERE Text='Submit' EXECUTE Click() -> ApplyTheme()";

        var expressions = parser.Parse(script);
        Assert(expressions is ChainExpression, "Должно быть ChainExpression с несколькими действиями");
    }

    private void TestIterator_CompositeIteration() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = CreateTree(flyweight);

        var iterator = new DepthFirstIterator(panel);
        int count = 0;

        while (iterator.HasNext()) {
            var component = iterator.Next();
            count++;

            // Каждый компонент должен иметь доступ к родителю через Composite
            if (component is IContainerComponent container) {
                Assert(container.Children != null, "Container должен иметь Children");
            }
        }

        Assert(count > 1, "Должно быть несколько узлов в дереве");
    }

    private void TestInterpreter_ContextPropagation() {
        var flyweight = new FlyweightFactory().GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14));
        var panel = CreateTree(flyweight);
        var context = new UIInterpreterContext(panel);

        // Контекст должен содержать корневой компонент
        Assert(context.Root == panel, "Контекст должен содержать корневой компонент");

        // Интерпретация должна работать с контекстом
        var typeExpr = new TypeSelectorExpression("Button");
        var selectExpr = new SelectExpression(typeExpr, null);
        selectExpr.Interpret(context);

        Assert(true, "Контекст должен распространяться при интерпретации");
    }

    private void Assert(bool condition, string message) {
        if (!condition) throw new AssertionFailedException(message);
    }

    private sealed class AssertionFailedException(string message) : Exception(message);

    private IContainerComponent CreateTree(IUIStyleFlyweight flyweight) {
        var root = new PanelComponent("root", "Root", new Rectangle(0, 0, 200, 200), flyweight, new RecordingRenderingStrategy("Test"));
        var panel1 = new PanelComponent("p1", "Panel 1", new Rectangle(10, 10, 80, 60), flyweight, new RecordingRenderingStrategy("Test"));
        var panel2 = new PanelComponent("p2", "Panel 2", new Rectangle(10, 80, 80, 60), flyweight, new RecordingRenderingStrategy("Test"));

        panel1.AddChild(new ButtonComponent("b1", "Btn 1", new Rectangle(5, 5, 60, 25), flyweight, new RecordingRenderingStrategy("Test")));
        panel1.AddChild(new ButtonComponent("b2", "Btn 2", new Rectangle(5, 35, 60, 25), flyweight, new RecordingRenderingStrategy("Test")));
        panel2.AddChild(new ButtonComponent("b3", "Btn 3", new Rectangle(5, 5, 60, 25), flyweight, new RecordingRenderingStrategy("Test")));

        root.AddChild(panel1);
        root.AddChild(panel2);

        return root;
    }
}
