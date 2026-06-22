using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Proxy;

namespace CrossPlatformUISimulator.Visitor;

public sealed class DependencyValidatorVisitor : IUIComponentVisitor
{
    private readonly List<ValidationViolation> _violations = [];
    private readonly HashSet<string> _visitedIds = [];
    private readonly Stack<string> _path = new();

    public IReadOnlyList<ValidationViolation> Violations => _violations;

    public void Visit(ButtonComponent button)
    {
        CheckDuplicateId(button.Id);
    }

    public void Visit(CheckBoxComponent checkBox)
    {
        CheckDuplicateId(checkBox.Id);
    }

    public void Visit(TextBoxComponent textBox)
    {
        CheckDuplicateId(textBox.Id);
    }

    public void Visit(SliderComponent slider)
    {
        CheckDuplicateId(slider.Id);
    }

    public void Visit(LabelComponent label)
    {
        CheckDuplicateId(label.Id);
    }

    public void Visit(PanelComponent panel)
    {
        CheckDuplicateId(panel.Id);
        ValidateChildren(panel);
    }

    public void Visit(DialogComponent dialog)
    {
        CheckDuplicateId(dialog.Id);
        ValidateChildren(dialog);
    }

    public void Visit(ProxyComponent proxy)
    {
        CheckDuplicateId(proxy.Id);
        if (proxy.IsMaterialized)
        {
            IUIComponent real = proxy.GetRealSubject();
            real.Accept(this);
        }
    }

    public void Visit(DecoratorComponent decorator)
    {
        CheckDuplicateId(decorator.Id);
    }

    private void CheckDuplicateId(string id)
    {
        if (_visitedIds.Contains(id))
        {
            _violations.Add(new ValidationViolation(ValidationViolationType.DuplicateId, $"Duplicate ID '{id}' found"));
        }
        else
        {
            _visitedIds.Add(id);
        }
    }

    private void ValidateChildren(IContainerComponent container)
    {
        _path.Push(container.Id);
        foreach (IUIComponent child in container.Children)
        {
            CheckCycle(container.Id, child);
            child.Accept(this);
        }
        _path.Pop();
    }

    private void CheckCycle(string parentId, IUIComponent child)
    {
        if (_path.Contains(child.Id))
        {
            _violations.Add(new ValidationViolation(
                ValidationViolationType.Cycle,
                $"Cycle detected: {child.Id} -> {string.Join(" -> ", _path.Reverse())}"));
        }
    }

    public ValidationReport GetReport() => new(_violations.Count == 0, _violations.ToArray());
}

public enum ValidationViolationType
{
    DuplicateId,
    Cycle,
    InvalidFlyweightReference,
    StateConflict
}

public sealed record ValidationViolation(ValidationViolationType Type, string Message);

public readonly record struct ValidationReport(bool IsValid, IReadOnlyList<ValidationViolation> Violations);
