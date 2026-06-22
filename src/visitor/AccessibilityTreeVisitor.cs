using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Proxy;

namespace CrossPlatformUISimulator.Visitor;

public sealed class AccessibilityTreeVisitor : IUIComponentVisitor
{
    private readonly List<AccessibleNode> _nodes = [];
    private int _currentIndex;

    public void Visit(ButtonComponent button)
    {
        if (IsAccessible(button))
        {
            _nodes.Add(new AccessibleNode(
                button.Id,
                "button",
                button.Text,
                button.Enabled,
                button.Visible,
                _currentIndex++));
        }
    }

    public void Visit(CheckBoxComponent checkBox)
    {
        if (IsAccessible(checkBox))
        {
            _nodes.Add(new AccessibleNode(
                checkBox.Id,
                "checkbox",
                checkBox.Text,
                checkBox.Enabled,
                checkBox.Visible,
                _currentIndex++));
        }
    }

    public void Visit(TextBoxComponent textBox)
    {
        if (IsAccessible(textBox))
        {
            _nodes.Add(new AccessibleNode(
                textBox.Id,
                "textbox",
                textBox.Text,
                textBox.Enabled,
                textBox.Visible,
                _currentIndex++));
        }
    }

    public void Visit(SliderComponent slider)
    {
        if (IsAccessible(slider))
        {
            _nodes.Add(new AccessibleNode(
                slider.Id,
                "slider",
                slider.Text,
                slider.Enabled,
                slider.Visible,
                _currentIndex++));
        }
    }

    public void Visit(LabelComponent label)
    {
        if (IsAccessible(label))
        {
            _nodes.Add(new AccessibleNode(
                label.Id,
                "label",
                label.Text,
                label.Enabled,
                label.Visible,
                _currentIndex++));
        }
    }

    public void Visit(PanelComponent panel)
    {
        if (IsAccessible(panel))
        {
            _nodes.Add(new AccessibleNode(
                panel.Id,
                "panel",
                panel.Text,
                panel.Enabled,
                panel.Visible,
                _currentIndex++));
        }
    }

    public void Visit(DialogComponent dialog)
    {
        if (IsAccessible(dialog))
        {
            _nodes.Add(new AccessibleNode(
                dialog.Id,
                "dialog",
                dialog.Text,
                dialog.Enabled,
                dialog.Visible,
                _currentIndex++));
        }
    }

    public void Visit(ProxyComponent proxy)
    {
        if (!proxy.IsMaterialized)
        {
            return;
        }

        if (IsAccessible(proxy))
        {
            _nodes.Add(new AccessibleNode(
                proxy.Id,
                "proxy",
                proxy.Text,
                proxy.Enabled,
                proxy.Visible,
                _currentIndex++));
        }
    }

    public void Visit(DecoratorComponent decorator)
    {
        if (IsAccessible(decorator))
        {
            _nodes.Add(new AccessibleNode(
                decorator.Id,
                "decorator",
                decorator.Text,
                decorator.Enabled,
                decorator.Visible,
                _currentIndex++));
        }
    }

    private static bool IsAccessible(IUIComponent component) =>
        component.Visible && component.Enabled;

    public AccessibilityTree GetTree() => new(_nodes.ToArray());
}

public readonly record struct AccessibilityTree(IReadOnlyList<AccessibleNode> Nodes);

public readonly record struct AccessibleNode(
    string Id,
    string Role,
    string Label,
    bool Enabled,
    bool Visible,
    int Index);
