using System.Collections;
using CrossPlatformUISimulator.Components;

namespace CrossPlatformUISimulator.Iterator {
    public interface IUIComponentIterator : IEnumerator<IUIComponent> {
        bool HasNext();
        IUIComponent Next();
    }
}
