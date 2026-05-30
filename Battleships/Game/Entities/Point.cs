namespace Battleships.Game.Entities
{
    // Координата клітинки на полі (від 0 до Width-1 / Height-1).
    public struct Point
    {
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int X { get; }
        public int Y { get; }

        public override string ToString() => $"({X}, {Y})";
    }
}
