namespace CrossPlatformUISimulator.Flyweight {
    public readonly record struct FlyweightStats(int Hits, int Misses, int TotalInstancesCreated) {
        private static FlyweightStats _instance = new(0, 0, 0);

        public static FlyweightStats Instance => _instance;

        internal static void Update(int hits, int misses, int instances) {
            _instance = new FlyweightStats(hits, misses, instances);
        }

        internal static void Reset() {
            _instance = new FlyweightStats(0, 0, 0);
        }
    }
}
