using CrossPlatformUISimulator.Capstone;
using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Factories;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Interpreter;
using CrossPlatformUISimulator.Mediator;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Lifecycle;
using CrossPlatformUISimulator.Tests;

namespace CrossPlatformUISimulator;

/// <summary>
/// Главная точка входа приложения.
/// Запускает все тесты и интеграционные раннеры.
/// </summary>
public static class Program {
    public static void Main(string[] args) {
        Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║       CrossPlatformUISimulator - All Patterns Test Suite      ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        var telemetry = ApplicationTelemetrySingleton.Instance;
        telemetry.ResetForTesting();

        var results = new TestResults();

        // ===== ЗАДАЧА 6: Flyweight + Proxy =====
        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ ЗАДАЧА 6: Flyweight + Proxy + Chain of Responsibility      │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        RunModule("Flyweight + Proxy Tests", () => {
            var test = new FlyweightProxyTests();
            test.RunAll((name, passed) => results.Add(name, passed));
            return (test.Passed, test.Failed);
        });

        // ===== ЗАДАЧА 7: Chain of Responsibility + Command =====
        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ ЗАДАЧА 7: Chain of Responsibility + Command               │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        RunModule("Chain + Command Tests", () => {
            var test = new ChainCommandTests();
            test.RunAll((name, passed) => results.Add(name, passed));
            return (test.Passed, test.Failed);
        });

        // ===== ЗАДАЧА 8: Iterator + Interpreter =====
        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ ЗАДАЧА 8: Iterator + Interpreter                          │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        RunModule("Iterator + Interpreter Tests", () => {
            var test = new IteratorInterpreterTests();
            test.RunAll((name, passed) => results.Add(name, passed));
            return (test.Passed, test.Failed);
        });

        // ===== ЗАДАЧА 9: Mediator + Memento =====
        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ ЗАДАЧА 9: Mediator + Memento                              │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        RunModule("Mediator + Memento Tests", () => {
            var test = new MediatorMementoTests();
            test.RunAll((name, passed) => results.Add(name, passed));
            return (test.Passed, test.Failed);
        });

        // ===== ЗАДАЧА 10: Observer + State =====
        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ ЗАДАЧА 10: Observer + State                               │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        RunModule("Observer + State Tests", () => {
            var test = new ObserverStateTests();
            test.RunAll((name, passed) => results.Add(name, passed));
            return (test.Passed, test.Failed);
        });

        // ===== ЗАДАЧА 11: Strategy + Template Method =====
        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ ЗАДАЧА 11: Strategy + Template Method                     │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        RunModule("Strategy + Template Tests", () => {
            var test = new StrategyTemplateTests();
            test.RunAll((name, passed) => results.Add(name, passed));
            return (test.Passed, test.Failed);
        });
        RunModule("Template Method Tests", () => {
            var test = new TemplateMethodTests();
            test.RunAll((name, passed) => results.Add(name, passed));
            return (test.Passed, test.Failed);
        });

        // ===== ЗАДАЧА 12: Visitor + Capstone =====
        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ ЗАДАЧА 12: Visitor + Capstone (Final)                     │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        RunModule("Visitor + Capstone Tests", () => {
            var test = new VisitorCapstoneTests();
            test.RunAll((name, passed) => results.Add(name, passed));
            return (test.Passed, test.Failed);
        });

        // ===== INTEGRATION RUNNERS =====
        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ INTEGRATION RUNNERS                                       │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

        RunRunner("LifecycleStrategyRunner", () => {
            var runner = new LifecycleStrategyRunner();
            runner.Run();
        });

        RunRunner("FullLifecycleCapstoneRunner", () => {
            var runner = new FullLifecycleCapstoneRunner();
            runner.Run();
        });

        RunRunner("DslSimulationRunner", () => {
            var runner = new DslSimulationRunner();
            runner.Run();
        });

        RunRunner("CheckpointSimulationRunner", () => {
            var runner = new CheckpointSimulationRunner();
            runner.Run();
        });

        RunRunner("ScaleTestRunner", () => {
            var runner = new ScaleTestRunner();
            runner.Run();
        });

        RunRunner("InteractiveSimulationRunner", () => {
            var runner = new InteractiveSimulationRunner();
            runner.Run();
        });

        RunRunner("ReactiveLifecycleRunner", () => {
            var runner = new ReactiveLifecycleRunner();
            runner.Run();
        });

        // ===== BENCHMARKS =====
        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│ BENCHMARKS (System.Diagnostics)                           │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

        RunRunner("Benchmarks", () => {
            Benchmarks.RunAll();
        });

        // ===== ИТОГОВЫЙ ОТЧЁТ =====
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    ИТОГОВЫЙ ОТЧЁТ                           ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
        Console.WriteLine($"\nВсего тестов: {results.Total}");
        Console.WriteLine($"[OK] Пройдено: {results.Passed}");
        Console.WriteLine($"[FAIL] Провалено: {results.Failed}");
        Console.WriteLine($"[SKIP] Пропущено: {results.Skipped}");
        Console.WriteLine($"\nУспешность: {(results.Total > 0 ? (double)results.Passed / results.Total * 100 : 0):F1}%");

        if (results.Failed > 0) {
            Console.WriteLine("\nНЕУДАЧНЫЕ ТЕСТЫ:");
            foreach (var failed in results.FailedTests) {
                Console.WriteLine($"   - {failed}");
            }
        }

        Console.WriteLine($"\nTelemetry операций: {telemetry.GetOperationCounts().Sum(k => k.Value)}");
        Console.WriteLine($"Flyweight hits/misses: {FlyweightStats.Instance.Hits}/{FlyweightStats.Instance.Misses}");
        Console.WriteLine($"Command history: {new CommandManager().History.Count}");

        Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
        Console.WriteLine("Завершено. Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    private static void RunModule(string name, Func<(int Passed, int Failed)> run) {
        Console.WriteLine($"\n[{name}]...");
        var (passed, failed) = run();
        Console.WriteLine($"   [OK] {passed} passed, [FAIL] {failed} failed");
    }

    private static void RunRunner(string name, Action run) {
        Console.WriteLine($"\n[{name}]...");
        try {
            run();
            Console.WriteLine($"   [OK] Успешно");
        } catch (Exception ex) {
            Console.WriteLine($"   [FAIL] Ошибка: {ex.Message}");
        }
    }
}

public sealed class TestResults {
    private readonly List<(string Name, bool Passed)> _results = [];

    public void Add(string name, bool passed) => _results.Add((name, passed));

    public int Total => _results.Count;
    public int Passed => _results.Count(r => r.Passed);
    public int Failed => _results.Count(r => !r.Passed);
    public int Skipped => 0;

    public IEnumerable<string> FailedTests => _results.Where(r => !r.Passed).Select(r => r.Name);
}