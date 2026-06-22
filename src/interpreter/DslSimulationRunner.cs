using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Interpreter;
using CrossPlatformUISimulator.Iterator;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator;

/// <summary>
/// Интеграционный раннер для DSL симуляции (Задача 8: Iterator + Interpreter).
/// </summary>
public sealed class DslSimulationRunner {
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;
    private readonly CommandManager _commandManager;

    public DslSimulationRunner() {
        _flyweightFactory = new FlyweightFactory();
        _themeFactory = new FluentThemeFactory(_flyweightFactory);
        _widgetFactory = new StandardWidgetFactory("Fluent", _flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        _commandManager = new CommandManager();
    }

    public void Run() {
        Console.WriteLine("=== DslSimulationRunner: Interpreter + Iterator ===\n");

        // 1. Строим дерево через Builder
        var builder = new DialogBuilder(_widgetFactory, _flyweightFactory);
        builder.SetTitle("DSL Dialog")
               .AddButton(new ButtonConfig { Id = "btn1", Text = "Button 1" })
               .AddButton(new ButtonConfig { Id = "btn2", Text = "Button 2" })
               .AddCheckBox(new CheckBoxConfig { Id = "chk1", Label = "Check 1" })
               .ConfigureTheme(_themeFactory);

        IDialog dialog = builder.Build();

        // 2. Парсим DSL скрипт
        string script = @"
SELECT Button WHERE Text CONTAINS 'Button'
CHAIN ApplyTheme THEN TransitionTo Loading
ACTION Click
";

        Console.WriteLine("Парсинг DSL скрипта:");
        Console.WriteLine(script);

        var context = new UIInterpreterContext(dialog, new IteratorFactory(), _commandManager, _flyweightFactory, ApplicationTelemetrySingleton.Instance);
        var parser = new UIParser();

        try {
            var rootExpression = parser.Parse(script);
            Console.WriteLine($"Распознано выражений: {rootExpression.Count}");

            foreach (var expr in rootExpression) {
                Console.WriteLine($"  Выполнение: {expr.GetType().Name}");
                expr.Interpret(context);
            }

            Console.WriteLine("DSL скрипт выполнен успешно");
        } catch (ParseException ex) {
            Console.WriteLine($"Ошибка парсинга: {ex.Message}");
        }

        // 3. Итерируемся по дереву
        Console.WriteLine("\nОбход дерева (Depth-First):");
        var iteratorFactory = new IteratorFactory();
        var dfsIterator = iteratorFactory.CreateDepthFirst(dialog);

        int count = 0;
        while (dfsIterator.HasNext() && count < 20) {
            var component = dfsIterator.Next();
            Console.WriteLine($"  - {component.GetType().Name}: {component.Id}");
            count++;
        }

        // 4. Итерируемся Breadth-First
        Console.WriteLine("\nОбход дерева (Breadth-First):");
        var bfsIterator = iteratorFactory.CreateBreadthFirst(dialog);
        count = 0;
        while (bfsIterator.HasNext() && count < 20) {
            var component = bfsIterator.Next();
            Console.WriteLine($"  - {component.GetType().Name}: {component.Id}");
            count++;
        }

        // 5. Memento: сохраняем снапшот
        var mementoManager = new UIMementoManager(dialog);
        mementoManager.SaveCheckpoint("after-dsl-execution");

        Console.WriteLine($"\nЧекпоинтов: {mementoManager.History.Count}");
        Console.WriteLine("=== DslSimulationRunner завершён ===\n");
    }
}