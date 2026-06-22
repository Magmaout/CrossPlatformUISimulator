using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Iterator;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Theme;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator;

/// <summary>
/// Интеграционный раннер для теста масштабируемости (Задача 6: Flyweight + Proxy).
/// </summary>
public sealed class ScaleTestRunner {
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;

    public ScaleTestRunner() {
        _flyweightFactory = new FlyweightFactory();
        _themeFactory = new FluentThemeFactory(_flyweightFactory);
        _widgetFactory = new StandardWidgetFactory("Fluent", _flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
    }

    public void Run() {
        Console.WriteLine("=== ScaleTestRunner: Flyweight + Proxy масштабирование ===\n");

        // 1. Строим большое дерево (1000+ компонентов)
        Console.WriteLine("Построение дерева из 1000 компонентов...");
        var builder = new DialogBuilder(_widgetFactory, _flyweightFactory);
        builder.SetTitle("Scale Test Dialog");

        for (int i = 0; i < 50; i++) {
            builder.AddButton(new ButtonConfig { Id = $"btn{i}", Text = $"Button {i}" });
        }

        for (int i = 0; i < 50; i++) {
            builder.AddCheckBox(new CheckBoxConfig { Id = $"chk{i}", Label = $"Check {i}" });
        }

        for (int i = 0; i < 50; i++) {
            builder.AddTextBox(new TextBoxConfig { Id = $"txt{i}", Placeholder = $"Text {i}" });
        }

        IUIComponent dialog = builder.Build();

        // Добавляем панели с детьми
        var rootPanel = dialog as PanelComponent;
        if (rootPanel is not null) {
            for (int i = 0; i < 20; i++) {
                var panel = new PanelComponent($"panel{i}", $"Panel {i}", new Rectangle(i * 10, i * 10, 100, 80),
                    _flyweightFactory.GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14)),
                    new Rendering.RecordingRenderingStrategy("Test"));

                for (int j = 0; j < 20; j++) {
                    panel.AddChild(new ButtonComponent($"p{i}b{j}", $"Btn {i}{j}", new Rectangle(j * 5, 0, 50, 25),
                        _flyweightFactory.GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14)),
                        new Rendering.RecordingRenderingStrategy("Test")));
                }

                rootPanel.AddChild(panel);
            }
        }

        Console.WriteLine($"Дерево построено.");

        // 2. Считаем компоненты через Iterator
        var iteratorFactory = new IteratorFactory();
        var iterator = iteratorFactory.CreateDepthFirst(dialog);

        int count = 0;
        while (iterator.HasNext()) {
            iterator.Next();
            count++;
        }

        Console.WriteLine($"Всего компонентов: {count}");

        // 3. Flyweight статистика
        var fwStats = _flyweightFactory.GetStats();
        Console.WriteLine($"\nFlyweight статистика:");
        Console.WriteLine($"  Hits: {fwStats.Hits}");
        Console.WriteLine($"  Misses: {fwStats.Misses}");
        Console.WriteLine($"  Создано инстансов: {fwStats.TotalInstancesCreated}");
        Console.WriteLine($"  Экономия памяти: {(fwStats.Hits > 0 ? fwStats.Hits * 100.0 / (fwStats.Hits + fwStats.Misses) : 0):F1}%");

        // 4. Visitor для анализа
        Console.WriteLine("\nАнализ дерева через Visitor:");
        var metricsVisitor = new Visitor.MetricsCollectorVisitor();
        dialog.Accept(metricsVisitor);

        var report = metricsVisitor.Report;
        Console.WriteLine($"  Total Nodes: {report.TotalNodes}");
        Console.WriteLine($"  Button Count: {report.ButtonCount}");
        Console.WriteLine($"  Panel Count: {report.PanelCount}");
        Console.WriteLine($"  CheckBox Count: {report.CheckBoxCount}");
        Console.WriteLine($"  TextBox Count: {report.TextBoxCount}");

        // 5. Proxy производительность
        Console.WriteLine("\nProxy производительность:");
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        var renderingContext = new Rendering.RecordingRenderingContext();
        dialog.Render(renderingContext);

        stopwatch.Stop();
        Console.WriteLine($"  Рендеринг: {stopwatch.ElapsedMilliseconds}ms");

        // 6. Memento для большого дерева
        Console.WriteLine("\nMemento для большого дерева:");
        var mementoManager = new Memento.UIMementoManager(dialog);
        mementoManager.SaveCheckpoint("scale-test-checkpoint");

        Console.WriteLine($"  Чекпоинтов: {mementoManager.History.Count}");

        Console.WriteLine("\n=== ScaleTestRunner завершён ===\n");
    }
}