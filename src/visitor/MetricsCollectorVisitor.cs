using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Proxy;

namespace CrossPlatformUISimulator.Visitor;

public sealed class MetricsCollectorVisitor : IUIComponentVisitor
{
    private int _totalNodes;
    private int _buttonCount;
    private int _checkBoxCount;
    private int _textBoxCount;
    private int _panelCount;
    private int _dialogCount;
    private int _proxyCount;
    private int _decoratorCount;
    private int _materializedProxyCount;

    public void Visit(ButtonComponent button)
    {
        _totalNodes++;
        _buttonCount++;
    }

    public void Visit(CheckBoxComponent checkBox)
    {
        _totalNodes++;
        _checkBoxCount++;
    }

    public void Visit(TextBoxComponent textBox)
    {
        _totalNodes++;
        _textBoxCount++;
    }

    public void Visit(SliderComponent slider)
    {
        _totalNodes++;
    }

    public void Visit(LabelComponent label)
    {
        _totalNodes++;
    }

    public void Visit(PanelComponent panel)
    {
        _totalNodes++;
        _panelCount++;
        // Посещаем дочерние элементы
        foreach (var child in panel.Children)
        {
            child.Accept(this);
        }
    }

    public void Visit(DialogComponent dialog)
    {
        _totalNodes++;
        _dialogCount++;
        // Посещаем дочерние элементы
        if (dialog is IContainerComponent container)
        {
            foreach (var child in container.Children)
            {
                child.Accept(this);
            }
        }
    }

    public void Visit(ProxyComponent proxy)
    {
        _totalNodes++;
        _proxyCount++;
        if (proxy.IsMaterialized)
        {
            _materializedProxyCount++;
        }
    }

    public void Visit(DecoratorComponent decorator)
    {
        _totalNodes++;
        _decoratorCount++;
    }

    public MetricsReport Report => new(
        _totalNodes,
        _buttonCount,
        _checkBoxCount,
        _textBoxCount,
        _panelCount,
        _dialogCount,
        _proxyCount,
        _materializedProxyCount,
        _decoratorCount);
}

public readonly record struct MetricsReport(
    int TotalNodes,
    int ButtonCount,
    int CheckBoxCount,
    int TextBoxCount,
    int PanelCount,
    int DialogCount,
    int ProxyCount,
    int MaterializedProxyCount,
    int DecoratorCount);
