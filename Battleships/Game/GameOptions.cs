using Battleships.Game.Entities;
using System.Collections.Generic;

namespace Battleships.Game
{
    // Правила матчу: розмір поля, склад флоту, затримка бота.
    public class GameOptions
    {
        private int[] sizes = new[] { 1, 1, 1, 1, 2, 2, 2, 3, 3, 4 };

        public int Width { get; set; } = 10;
        public int Height { get; set; } = 10;

        // Затримка перед пострілом бота (секунди).
        public int BotThinkTime { get; set; } = 1;

        public void SetShipSizes(params int[] sizes)
        {
            this.sizes = sizes;
        }

        public Field CreateField()
        {
            return new Field(Width, Height);
        }

        public IEnumerable<Ship> CreateFleet()
        {
            foreach (var size in sizes)
                yield return new Ship(size);
        }
    }
}
