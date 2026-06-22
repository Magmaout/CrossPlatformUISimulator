using CrossPlatformUISimulator.Builder;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Theme;

namespace CrossPlatformUISimulator;

/// <summary>
/// Интеграционный раннер для симуляции чекпоинтов (Задача 9: Mediator + Memento).
/// </summary>
public sealed class CheckpointSimulationRunner {
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;
    private readonly CommandManager _commandManager;

    public CheckpointSimulationRunner() {
        _flyweightFactory = new FlyweightFactory();
        _themeFactory = new FluentThemeFactory(_flyweightFactory);
        _widgetFactory = new StandardWidgetFactory("Fluent", _flyweightFactory, () => new Rendering.RecordingRenderingStrategy("Test"));
        _commandManager = new CommandManager();
    }

    public void Run() {
        Console.WriteLine("=== CheckpointSimulationRunner: Memento + Command ===\n");

        // 1. Строим дерево
        var builder = new DialogBuilder(_widgetFactory, _flyweightFactory);
        builder.SetTitle("Checkpoint Dialog")
               .AddButton(new ButtonConfig { Id = "btn1", Text = "Button 1" })
               .AddButton(new ButtonConfig { Id = "btn2", Text = "Button 2" })
               .ConfigureTheme(_themeFactory);

        IUIComponent dialog = builder.Build();

        // 2. Создаём MementoManager
        var mementoManager = new UIMementoManager(dialog);

        // 3. Симулируем изменения с чекпоинтами
        Console.WriteLine("Симуляция изменений с чекпоинтами:");

        if (dialog is IUIComponent root) {
            // V1: Начальное состояние
            mementoManager.SaveCheckpoint("v1-initial");
            Console.WriteLine("  Сохранён v1-initial");

            // V2: Перемещаем кнопку
            var btn1 = FindComponent(root, "btn1");
            if (btn1 is not null) {
                _commandManager.Execute(new MoveComponentCommand(btn1, new Point(50, 50)));
                mementoManager.SaveCheckpoint("v2-moved-btn1");
                Console.WriteLine("  Сохранён v2-moved-btn1");
            }

            // V3: Добавляем панель
            if ((dialog as PanelComponent) is { } panel) {
                var newPanel = new PanelComponent("newPanel", "New Panel", new Rectangle(100, 100, 200, 150),
                    _flyweightFactory.GetFlyweight(new StyleKey("Fluent", "Default", "Segoe UI", 14)),
                    new Rendering.RecordingRenderingStrategy("Test"));
                panel.AddChild(newPanel);
                mementoManager.SaveCheckpoint("v3-added-panel");
                Console.WriteLine("  Сохранён v3-added-panel");
            }

            // V4: Меняем состояние
            if (btn1 is not null) {
                _commandManager.Execute(new TransitionStateCommand(btn1, new State.LoadingState()));
                mementoManager.SaveCheckpoint("v4-loading-state");
                Console.WriteLine("  Сохранён v4-loading-state");
            }
        }

        // 4. Восстанавливаем из чекпоинтов
        Console.WriteLine("\nВосстановление из чекпоинтов:");

        Console.WriteLine("  Восстанавливаем v2-moved-btn1...");
        mementoManager.RestoreCheckpoint("v2-moved-btn1");

        Console.WriteLine("  Восстанавливаем v1-initial...");
        mementoManager.RestoreCheckpoint("v1-initial");

        // 5. Выводим статистику
        Console.WriteLine($"\nВсего чекпоинтов: {mementoManager.History.Count}");
        Console.WriteLine($"Команд в истории: {_commandManager.History.Count}");

        Console.WriteLine("\nИстория чекпоинтов:");
        foreach (var checkpoint in mementoManager.History.Take(10)) {
            Console.WriteLine($"  - {checkpoint.Label}");
        }

        Console.WriteLine("\n=== CheckpointSimulationRunner завершён ===\n");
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