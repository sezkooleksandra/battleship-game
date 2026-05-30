using Battleships.Game;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Battleships.Game.Entities
{
    // Ігрове поле: флот, постріли, розміщення та обстріл.
    public class Field
    {
        private readonly HashSet<Ship> ships = new HashSet<Ship>();
        private readonly HashSet<Point> shots = new HashSet<Point>();

        public Field(int width, int height)
        {
            Width = width;
            Height = height;
        }

        // Викликається після зміни кораблів або пострілів (оновлення UI).
        public event Action Updated;

        public int Width { get; }
        public int Height { get; }

        // Додає корабель до флоту (ще без координат на сітці).
        public void AddShip(Ship ship)
        {
            ships.Add(ship);
            Updated?.Invoke();
        }

        public IReadOnlyList<Ship> GetShips()
        {
            return ships.ToList();
        }

        // Наступний корабль без позиції — спочатку найбільший.
        public Ship GetShipToPutOrNull()
        {
            return ships
                .Where(ship => !ship.Position.HasValue)
                .OrderByDescending(ship => ship.Size)
                .FirstOrDefault();
        }

        // Ставить корабель у точку; false — не вміщується в межі поля.
        public bool PutShip(Ship ship, Point point)
        {
            if (!ships.Contains(ship))
                throw new InvalidOperationException();

            var dx = 1;
            var dy = 1;
            if (ship.Direction == Direction.Horizontal)
                dx = ship.Size;
            else
                dy = ship.Size;

            if (0 <= point.X && point.X + dx <= Width
                && 0 <= point.Y && point.Y + dy <= Height)
            {
                ship.Position = point;
                Updated?.Invoke();
                return true;
            }
            ship.Position = null;
            Updated?.Invoke();
            return false;
        }

        // Кораблі, що займають клітинку.
        public IReadOnlyList<Ship> GetShipsAt(Point point)
        {
            var result = ships
                .Where(ship => ship.GetPositionPoints().Contains(point))
                .OrderBy(ship => ship.Size)
                .ToList();
            return result;
        }

        // Повертає корабель на 90°; при нестачі місця зсуває або скидає позицію.
        public bool ChangeShipDirection(Ship ship)
        {
            if (!ships.Contains(ship))
                throw new InvalidOperationException();

            if (!ship.Position.HasValue)
                return false;

            var position = ship.Position.Value;
            if (ship.Direction == Direction.Horizontal)
            {
                var overflow = position.Y + ship.Size - Height;
                if (overflow > 0)
                {
                    var newPosition = new Point(position.X, position.Y - overflow);
                    if (newPosition.Y < 0)
                    {
                        ship.Position = null;
                        Updated?.Invoke();
                        return false;
                    }

                    ship.Position = newPosition;
                }
                ship.Direction = Direction.Vertical;
            }
            else
            {
                var overflow = position.X + ship.Size - Width;
                if (overflow > 0)
                {
                    var newPosition = new Point(position.X - overflow, position.Y);
                    if (newPosition.X < 0)
                    {
                        ship.Position = null;
                        Updated?.Invoke();
                        return false;
                    }

                    ship.Position = newPosition;
                }
                ship.Direction = Direction.Horizontal;
            }
            Updated?.Invoke();
            return true;
        }

        // Клітинки кораблів, що торкаються зони іншого корабля (заборонене розміщення).
        public ISet<Point> GetConflictingPoints()
        {
            var shipToRoundMap = ships.ToDictionary(ship => ship, GetShipRoundPoints);

            var result = new HashSet<Point>();
            foreach (var ship in ships)
            {
                var positionPoints = ship.GetPositionPoints();
                foreach (var point in positionPoints)
                {
                    var isPointInOtherShipRound = shipToRoundMap
                        .Any(pair => !pair.Key.Equals(ship) && pair.Value.Contains(point));
                    if (isPointInOtherShipRound)
                        result.Add(point);
                }
            }
            return result;
        }

        // Постріл по клітинці; при знищенні корабля позначає сусідні клітинки.
        public ShotResult ShootTo(Point point)
        {
            if (shots.Contains(point))
                return ShotResult.Cancel;

            shots.Add(point);

            var ship = GetShipsAt(point).FirstOrDefault();
            if (ship == null)
            {
                Updated?.Invoke();
                return ShotResult.Miss;
            }

            var willBlow = ship.GetPositionPoints()
                .All(p => shots.Contains(p));

            if (willBlow)
            {
                shots.UnionWith(GetShipRoundPoints(ship));
                Updated?.Invoke();
                return ShotResult.Killed;
            }

            Updated?.Invoke();
            return ShotResult.Hit;
        }

        // Клітинки навколо корабля (в межах поля) після повного знищення.
        private HashSet<Point> GetShipRoundPoints(Ship ship)
        {
            var result = ship.GetPositionPoints()
                .SelectMany(p => p.GetRoundPoints())
                .Where(p => 0 <= p.X && p.X < Width && 0 <= p.Y && p.Y < Height)
                .ToHashSet();
            return result;
        }

        public ISet<Point> GetShots()
        {
            return shots.ToHashSet();
        }

        // Чи залишились у корабля непошкоджені клітинки.
        public bool IsAlive(Ship ship)
        {
            if (!ships.Contains(ship))
                throw new InvalidOperationException();

            return ship.GetPositionPoints().Any(p => !shots.Contains(p));
        }

        public bool HasAliveShips()
        {
            return ships.Any(ship => IsAlive(ship));
        }
    }
}
