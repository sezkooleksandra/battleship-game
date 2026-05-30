using Battleships.Game.Entities;

namespace Battleships.Game
{
    // Дані про щойно зроблений постріл (для рядка статусу в UI).
    public class ShotReport
    {
        public ShotReport(Player shooter, ShotResult result)
        {
            Shooter = shooter;
            Result = result;
        }

        public Player Shooter { get; }
        public ShotResult Result { get; }
    }
}
