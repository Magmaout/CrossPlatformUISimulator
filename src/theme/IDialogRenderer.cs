using CrossPlatformUISimulator.Components;
using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Theme {
    public interface IDialogRenderer {
        void Show(IContainerComponent dialog, IRenderingContext context);
    }
}
