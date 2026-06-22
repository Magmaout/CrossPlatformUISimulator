using CrossPlatformUISimulator.Commands;
using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Proxy;

namespace CrossPlatformUISimulator.Interpreter {
    public sealed class ActionExpression(string name, IReadOnlyList<string> args) : IExpression {
        public void Interpret(UIInterpreterContext context) {
            List<IUICommand> commands = [];
            foreach (Components.IUIComponent component in context.Selection) {
                if (name.Equals("ApplyTheme", StringComparison.OrdinalIgnoreCase)) {
                    string theme = args.Count > 0 ? args[0] : "Fluent";
                    commands.Add(new ApplyThemeCommand(component, context.FlyweightFactory, new StyleKey(theme, "Dsl", "Segoe UI", 14)));
                } else if (name.Equals("SetPosition", StringComparison.OrdinalIgnoreCase)) {
                    int x = int.Parse(args[0], System.Globalization.CultureInfo.InvariantCulture);
                    int y = int.Parse(args[1], System.Globalization.CultureInfo.InvariantCulture);
                    commands.Add(new MoveComponentCommand(component, new Point(x, y)));
                } else if (name.Equals("Lock", StringComparison.OrdinalIgnoreCase) && component is ProtectionProxy protectionProxy) {
                    commands.Add(new InlineCommand("Lock", protectionProxy.LockComponent, () => { }));
                } else {
                    throw new InvalidOperationException($"Unsupported DSL action '{name}'.");
                }
            }

            context.CommandManager.Execute(new MacroCommand(commands, $"DSL {name}"));
        }

        public int Count => 0;

        public IExpression this[int index] => throw new IndexOutOfRangeException("ActionExpression has no child expressions.");

        public IEnumerator<IExpression> GetEnumerator() => System.Linq.Enumerable.Empty<IExpression>().GetEnumerator();

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

        private sealed class InlineCommand(string description, Action execute, Action undo) : IUICommand {
            public string Description { get; } = description;

            public void Execute() => execute();

            public void Undo() => undo();
        }
    }
}
