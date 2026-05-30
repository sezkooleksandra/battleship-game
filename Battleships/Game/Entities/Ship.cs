using System.Collections.Generic;
using System.Linq;

namespace Battleships.Game.Entities
{
    // Корабель заданого розміру; Position null — ще не поставлений на поле.
    public class Ship
    {
        public Ship(int size)
        {
            Size = size;
        }

        public int Size { get; }

        public Direction Direction { get; set; } = Direction.Horizontal;

        public Point? Position { get; set; } = null;

        // Усі клітинки, які займає корабель (порожній список, якщо не розміщений).
        public IReadOnlyList<Point> GetPositionPoints()
        {
            if (Position.HasValue)
            {
                var p = Position.Value;
                return Enumerable
                    .Range(0, Size)
                    .Select(delta => Direction == Direction.Horizontal
                        ? new Point(p.X + delta, p.Y)
                        : new Point(p.X, p.Y + delta))
                    .ToList();
            }
            return new Point[0];
        }
    }
}
