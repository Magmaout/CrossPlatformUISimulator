namespace CrossPlatformUISimulator.Geometry {
    public readonly record struct Rectangle(int X, int Y, int Width, int Height) {
        public Point Position => new(X, Y);

        public Size Size => new(Width, Height);

        public bool Contains(Point point) =>
            point.X >= X && point.X <= X + Width && point.Y >= Y && point.Y <= Y + Height;

        public Rectangle MoveTo(Point position) => this with { X = position.X, Y = position.Y };
    }
}
