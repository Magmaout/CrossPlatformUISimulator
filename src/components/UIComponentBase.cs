using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Memento;
using CrossPlatformUISimulator.Observer;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.State;
using CrossPlatformUISimulator.Telemetry;
using CrossPlatformUISimulator.Visitor;

namespace CrossPlatformUISimulator.Components {
    public abstract class UIComponentBase : IUIComponent {
        private readonly object _stateGate = new();
        private readonly SafeObserverSubject _subject;
        private IRenderingStrategy _renderingStrategy;
        private IComponentState _currentState = new NormalState();
        private bool _disposed;

        protected UIComponentBase(
            string id,
            string text,
            Rectangle boundingBox,
            IUIStyleFlyweight style,
            IRenderingStrategy renderingStrategy) {
            Id = id;
            Text = text;
            BoundingBox = boundingBox;
            Style = style;
            _renderingStrategy = renderingStrategy;
            _subject = new SafeObserverSubject(this);
            _subject.Attach(new TelemetryObserver(ApplicationTelemetrySingleton.Instance));
        }

        public string Id { get; }

        public string Text { get; private set; }

        public bool Visible { get; protected set; } = true;

        public bool Enabled { get; protected set; } = true;

        public Rectangle BoundingBox { get; private set; }

        public IUIStyleFlyweight Style { get; private set; }

        public string StateName => _currentState.StateName;

        protected IRenderingStrategy RenderingStrategy => _renderingStrategy;

        public virtual void Render(IRenderingContext context) {
            ArgumentNullException.ThrowIfNull(context);
            _currentState.HandleRender(this, context);
            _renderingStrategy.DrawBackground(BoundingBox, Style.Palette.Background, context);
            _renderingStrategy.DrawBorder(BoundingBox, Style.Palette.Border, 1, context);
            _renderingStrategy.DrawText(Text, Style.Font, BoundingBox.Position, Style.Palette.Foreground, context);
        }

        public virtual void SetPosition(Point position) {
            BoundingBox = BoundingBox.MoveTo(position);
            Publish("Position", string.Empty, position.ToString());
        }

        public virtual void SetText(string text) {
            ArgumentException.ThrowIfNullOrWhiteSpace(text);
            string old = Text;
            Text = text;
            Publish("Text", old, text);
        }

        public virtual void SetStyle(IUIStyleFlyweight style) {
            ArgumentNullException.ThrowIfNull(style);
            IUIStyleFlyweight old = Style;
            Style = style;
            Publish("Style", old.StyleId.ToString(), style.StyleId.ToString());
        }

        public void SwitchRenderingStrategy(IRenderingStrategy newStrategy) {
            ArgumentNullException.ThrowIfNull(newStrategy);
            IRenderingStrategy old = Interlocked.Exchange(ref _renderingStrategy, newStrategy);
            old.DisposeResources();
            ApplicationTelemetrySingleton.Instance.LogOperation("Bridge", "SwitchStrategy", TimeSpan.Zero, newStrategy.Name);
        }

        public void TransitionTo(IComponentState newState) {
            ArgumentNullException.ThrowIfNull(newState);
            lock (_stateGate) {
                IComponentState old = _currentState;
                if (ReferenceEquals(old, newState)) {
                    return;
                }

                old.Exit(this);
                _currentState = newState;
                newState.Enter(this);
                Publish("State", old.StateName, newState.StateName);
            }
        }

        public void HandleClick() => _currentState.HandleClick(this);

        public virtual T? FindById<T>(string id) where T : class, IUIComponent =>
            Id == id && this is T matched ? matched : null;

        public abstract IUIComponent Clone();

        public abstract void Accept(IUIComponentVisitor visitor);

        public virtual IMemento CreateMemento() =>
            new ComponentSnapshot {
                Id = Id,
                Text = Text,
                Visible = Visible,
                Enabled = Enabled,
                BoundingBox = BoundingBox,
                StyleKey = new StyleKey(Style.Font.Family, "Snapshot", Style.Font.Family, Style.Font.Size),
                StateName = StateName,
                Children = []
            };

        public virtual void Restore(IMemento memento) {
            if (memento is not ComponentSnapshot snapshot || snapshot.Id != Id) {
                throw new MementoIncompatibleException($"Snapshot is incompatible with component {Id}.");
            }

            Text = snapshot.Text;
            Visible = snapshot.Visible;
            Enabled = snapshot.Enabled;
            BoundingBox = snapshot.BoundingBox;
            TransitionTo(snapshot.StateName == "Loading" ? new LoadingState() : snapshot.StateName == "Error" ? new ErrorState("restored") : new NormalState());
        }

        public virtual void Dispose() {
            if (_disposed) {
                return;
            }

            _disposed = true;
            _subject.Dispose();
            _renderingStrategy.DisposeResources();
        }

        protected void Publish(string type, string oldValue, string newValue) =>
            _subject.Notify(new UIStateChangeData {
                StateType = type,
                OldValue = oldValue,
                NewValue = newValue,
                Timestamp = DateTime.UtcNow
            });
    }
}
