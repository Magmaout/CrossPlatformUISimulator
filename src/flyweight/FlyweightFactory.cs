using System.Collections.Concurrent;
using CrossPlatformUISimulator.Rendering;
using CrossPlatformUISimulator.Telemetry;

namespace CrossPlatformUISimulator.Flyweight {
    public sealed class FlyweightFactory {
        private readonly ConcurrentDictionary<StyleKey, Lazy<IUIStyleFlyweight>> _styles = new();
        private int _hits;
        private int _misses;

        public IUIStyleFlyweight GetFlyweight(StyleKey key) {
            bool created = false;
            Lazy<IUIStyleFlyweight> lazy = _styles.GetOrAdd(key, current => {
                created = true;
                return new Lazy<IUIStyleFlyweight>(() => Create(current), LazyThreadSafetyMode.ExecutionAndPublication);
            });

            if (created) {
                Interlocked.Increment(ref _misses);
            } else {
                Interlocked.Increment(ref _hits);
            }

            return lazy.Value;
        }

        public FlyweightStats GetStats() {
            var stats = new FlyweightStats(_hits, _misses, _styles.Count);
            FlyweightStats.Update(_hits, _misses, _styles.Count);
            return stats;
        }

        public void ResetStats() {
            _hits = 0;
            _misses = 0;
            FlyweightStats.Reset();
        }

        private static IUIStyleFlyweight Create(StyleKey key) {
            ApplicationTelemetrySingleton.Instance.LogOperation("Flyweight", "Create", TimeSpan.Zero, key.ToString());
            return new UIStyleFlyweight {
                StyleId = Guid.NewGuid(),
                Font = new FontMetrics(key.FontFamily, key.FontSize),
                Palette = key.Theme.Equals("Cupertino", StringComparison.OrdinalIgnoreCase)
                    ? new ColorPalette {
                        Background = new Color(246, 246, 248),
                        Foreground = new Color(28, 28, 30),
                        Accent = new Color(0, 122, 255),
                        Border = new Color(174, 174, 178)
                    }
                    : new ColorPalette {
                        Background = new Color(243, 246, 249),
                        Foreground = new Color(32, 36, 40),
                        Accent = new Color(0, 120, 212),
                        Border = new Color(96, 94, 92)
                    },
                IconBytes = ReadOnlyMemory<byte>.Empty
            };
        }
    }
}
