using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.Strategy;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Geometry;

namespace CrossPlatformUISimulator.Lifecycle;

/// <summary>
/// Жизненный цикл для сложных контейнеров с детьми и стратегией layout.
/// </summary>
public sealed class ComplexContainerLifecycle : UIComponentLifecycleBase {
    private bool _initialized;
    private bool _childrenLoaded;
    private ILayoutStrategy? _layoutStrategy;

    protected override void Initialize(UIContext ctx) {
        if (_initialized) return;
        _initialized = true;
        NotifyStepCompleted(ctx, "Initialize-Container");
    }

    protected override void LoadResources(UIContext ctx) {
        if (ctx.Component is IContainerComponent container) {
            _childrenLoaded = container.Children.Count > 0;
        }
        NotifyStepCompleted(ctx, "LoadResources-Container");
    }

    protected override void ApplyTheme(UIContext ctx) {
        NotifyStepCompleted(ctx, "ApplyTheme-Container");
    }

    protected override bool Validate(UIContext ctx) {
        if (ctx.Component is not IContainerComponent container) {
            return false;
        }

        bool hasValidChildren = true;
        foreach (var child in container.Children) {
            if (string.IsNullOrEmpty(child.Id)) {
                hasValidChildren = false;
                break;
            }
        }

        NotifyStepCompleted(ctx, "Validate-Container");
        return hasValidChildren;
    }

    protected override void OnValidationFailed(UIContext ctx) {
        NotifyStepCompleted(ctx, "OnValidationFailed-Container");
    }

    protected override void PreRender(UIContext ctx) {
        if (ctx.Component is IContainerComponent container && _layoutStrategy is not null) {
            var layoutContext = new LayoutContext(10, 10, new Size(400, 300), 1.0);
            var bounds = _layoutStrategy.CalculateBounds(container, layoutContext);
            NotifyStepCompleted(ctx, "Layout-Calculated");
        }
    }

    protected override void Render(UIContext ctx) {
        if (ctx.Component is not IContainerComponent container) return;

        var renderingContext = new Rendering.RecordingRenderingContext();

        if (_layoutStrategy is not null) {
            var layoutContext = new LayoutContext(10, 10, new Size(400, 300), 1.0);
            var bounds = _layoutStrategy.CalculateBounds(container, layoutContext);
            foreach (var (component, rect) in bounds) {
                component.SetPosition(rect.Position);
            }
        }

        container.Render(renderingContext);
        NotifyStepCompleted(ctx, "Render-Container");
    }

    protected override void PostRender(UIContext ctx) {
        NotifyStepCompleted(ctx, "PostRender-Container");
    }

    protected override void Cleanup(UIContext ctx) {
        _initialized = false;
        _childrenLoaded = false;
        NotifyStepCompleted(ctx, "Cleanup-Container");
    }

    public void SetLayoutStrategy(ILayoutStrategy strategy) {
        _layoutStrategy = strategy;
    }
}
