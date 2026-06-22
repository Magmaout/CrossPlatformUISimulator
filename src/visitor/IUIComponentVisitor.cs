using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Decorators;
using CrossPlatformUISimulator.Proxy;

namespace CrossPlatformUISimulator.Visitor {
    public interface IUIComponentVisitor {
        void Visit(ButtonComponent button);

        void Visit(CheckBoxComponent checkBox);

        void Visit(TextBoxComponent textBox);

        void Visit(SliderComponent slider);

        void Visit(LabelComponent label);

        void Visit(PanelComponent panel);

        void Visit(DialogComponent dialog);

        void Visit(ProxyComponent proxy);

        void Visit(DecoratorComponent decorator);
    }
}
