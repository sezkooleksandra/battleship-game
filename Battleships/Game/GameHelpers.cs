using Battleships.Game.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Battleships.Game
{
    // Допоміжні методи для поля та точок (бот, автоматична розстановка).
    public static class GameHelpers
    {
        private static Random random = new Random();

        // Вісім сусідніх клітинок (включно з діагоналями).
        public static IEnumerable<Point> GetRoundPoints(this Point point)
        {
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    yield return new Point(point.X + dx, point.Y + dy);
        }

        // Випадкова вільна клітинка для пострілу бота.
        public static Point GenerateRandomShot(this Field field)
        {
            var shots = field.GetShots();

            for (var i = 0; i < 1000; i++)
            {
                var x = random.Next(0, field.Width);
                var y = random.Next(0, field.Height);
                var point = new Point(x, y);
                if (!shots.Contains(point))
                    return point;
            }

            for (var x = 0; x < field.Width; x++)
            {
                for (var y = 0; y < field.Height; y++)
                {
                    var point = new Point(x, y);
                    if (!shots.Contains(point))
                        return point;
                }
            }

            return new Point(0, 0);
        }

        // Автоматична розстановка всього флоту без конфліктів.
        public static bool ArrangeShipsAutomatically(this Field field)
        {
            for (var i = 0; i < 1000; i++)
            {
                field.RemoveAllShips();
                if (field.TryArrangeShips(1000))
                    return true;
            }
            return false;
        }

        // Знімає всі кораблі з поля (позиція скидається).
        private static void RemoveAllShips(this Field field)
        {
            foreach (var ship in field.GetShips().Where(it => it.Position != null))
                field.PutShip(ship, new Point(-1, -1));
        }

        // Кілька випадкових спроб розставити кораблі без позиції.
        private static bool TryArrangeShips(this Field field, int steps)
        {
            for (var i = 0; i < steps; i++)
            {
                var ship = field.GetShipToPutOrNull();
                if (ship == null)
                    break;
                var x = random.Next(0, field.Width);
                var y = random.Next(0, field.Height);
                field.PutShip(ship, new Point(x, y));
                if (random.Next(0, 2) == 1)
                    field.ChangeShipDirection(ship);

                if (field.GetConflictingPoints().Any())
                    field.PutShip(ship, new Point(-1, -1));
            }

            return field.GetShipToPutOrNull() == null
                && !field.GetConflictingPoints().Any();
        }
    }
}
