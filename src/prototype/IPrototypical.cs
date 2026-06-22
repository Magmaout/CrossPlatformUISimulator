namespace CrossPlatformUISimulator.Prototype {
    /// <summary>Creates an explicit deep clone of the object graph owned by the instance.</summary>
    public interface IPrototypical<out T> where T : class {
        T Clone();
    }
}
