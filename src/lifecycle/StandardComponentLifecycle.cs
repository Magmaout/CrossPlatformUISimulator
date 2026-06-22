using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Lifecycle;

/// <summary>
/// Стандартный жизненный цикл для простых компонентов (Button, Label, CheckBox).
/// </summary>
public sealed class StandardComponentLifecycle : UIComponentLifecycleBase {
    private bool _initialized;
    private bool _validated;

    protected override void Initialize(UIContext ctx) {
        if (_initialized) return;
        _initialized = true;
        NotifyStepCompleted(ctx, "Initialize");
    }

    protected override void LoadResources(UIContext ctx) {
        NotifyStepCompleted(ctx, "LoadResources");
    }

    protected override void ApplyTheme(UIContext ctx) {
        NotifyStepCompleted(ctx, "ApplyTheme");
    }

    protected override bool Validate(UIContext ctx) {
        _validated = ctx.Component is not null && !string.IsNullOrEmpty(ctx.Component.Id);
        NotifyStepCompleted(ctx, "Validate");
        return _validated;
    }

    protected override void OnValidationFailed(UIContext ctx) {
        NotifyStepCompleted(ctx, "OnValidationFailed");
    }

    protected override void PreRender(UIContext ctx) {
        NotifyStepCompleted(ctx, "PreRender");
    }

    protected override void Render(UIContext ctx) {
        if (ctx.Component is not null && ctx.CancellationToken == default) {
            var renderingContext = new Rendering.RecordingRenderingContext();
            ctx.Component.Render(renderingContext);
        }
        NotifyStepCompleted(ctx, "Render");
    }

    protected override void PostRender(UIContext ctx) {
        NotifyStepCompleted(ctx, "PostRender");
    }

    protected override void Cleanup(UIContext ctx) {
        _initialized = false;
        _validated = false;
        NotifyStepCompleted(ctx, "Cleanup");
    }
}
