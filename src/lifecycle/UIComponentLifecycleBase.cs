using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Lifecycle;

/// <summary>
/// Базовый класс для жизненного цикла компонентов (Template Method pattern).
/// Определяет фиксированный скелет алгоритма с защищёнными хуками.
/// </summary>
public abstract class UIComponentLifecycleBase {
    /// <summary>
    /// Финализированный скелет жизненного цикла. Переопределять запрещено.
    /// </summary>
    public void ExecuteLifecycle(UIContext ctx) {
        Initialize(ctx);
        LoadResources(ctx);
        ApplyTheme(ctx);
        if (!Validate(ctx)) {
            OnValidationFailed(ctx);
            return;
        }
        PreRender(ctx);
        Render(ctx);
        PostRender(ctx);
        Cleanup(ctx);
    }

    protected abstract void Initialize(UIContext ctx);
    protected virtual void LoadResources(UIContext ctx) { }
    protected virtual void ApplyTheme(UIContext ctx) { }
    protected abstract bool Validate(UIContext ctx);
    protected virtual void OnValidationFailed(UIContext ctx) { }
    protected virtual void PreRender(UIContext ctx) { }
    protected abstract void Render(UIContext ctx);
    protected virtual void PostRender(UIContext ctx) { }
    protected virtual void Cleanup(UIContext ctx) { }

    protected void NotifyStepCompleted(UIContext ctx, string stepName) {
        ctx.Telemetry?.LogOperation("Lifecycle", stepName, TimeSpan.Zero, ctx.Component?.Id ?? "unknown");
    }
}

/// <summary>
/// Контекст жизненного цикла компонента.
/// </summary>
public readonly record struct UIContext(
    IUIComponent? Component,
    IApplicationTelemetry? Telemetry,
    IUIStateSubject? Subject,
    CancellationToken CancellationToken = default
);
