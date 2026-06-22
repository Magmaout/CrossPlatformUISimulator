using CrossPlatformUISimulator.Flyweight;
using CrossPlatformUISimulator.Geometry;
using CrossPlatformUISimulator.Rendering;

namespace CrossPlatformUISimulator.Components {
    public abstract class LeafComponentBase(
        string id,
        string text,
        Rectangle boundingBox,
        IUIStyleFlyweight style,
        IRenderingStrategy renderingStrategy)
        : UIComponentBase(id, text, boundingBox, style, renderingStrategy), ILeafComponent;
}
