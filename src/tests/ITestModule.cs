namespace CrossPlatformUISimulator.Tests;

/// <summary>
/// Интерфейс для модуля тестов.
/// </summary>
internal interface ITestModule {
    int Passed { get; }
    int Failed { get; }
    void RunAll(Action<string, bool> report);
}
