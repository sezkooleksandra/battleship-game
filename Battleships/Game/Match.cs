using Battleships.Game.Entities;
using System;
using System.Linq;

namespace Battleships.Game
{
    // Логіка одного матчу: етапи, гравці, ходи, постріли.
    public class Match
    {
        private GameStage stage = GameStage.NotStarted;
        private Player firstPlayer = null;
        private Player secondPlayer = null;
        private bool isFirstPlayerCurrent = false;
        private GameOptions options = new GameOptions();

        public Match(Action<GameOptions> configureOptions = null)
        {
            configureOptions?.Invoke(options);
        }

        public GameOptions Options => options;

        public GameStage Stage => stage;
        public event Action<GameStage> StageChanged;

        public Player FirstPlayer => firstPlayer;
        public Player SecondPlayer => secondPlayer;
        public Player CurrentPlayer => isFirstPlayerCurrent ? firstPlayer : secondPlayer;
        public event Action<Player> CurrentPlayerChanged;

        // Після пострілу — наступний хід (промах або продовження після влучання).
        public event Action ReadyToShoot;
        public event Action<ShotReport> ShotCompleted;

        // Створює гравців, поля, флот і переходить до розстановки.
        public void Start(string firstPlayerName, string secondPlayerName)
        {
            firstPlayer = CreatePlayer(firstPlayerName);
            secondPlayer = CreatePlayer(secondPlayerName);
            isFirstPlayerCurrent = true;
            CurrentPlayerChanged?.Invoke(CurrentPlayer);
            ChangeStage(GameStage.ArrangingShips);
        }

        public void PlayAgain()
        {
            Start("Human", "Bot");
        }

        // Чи можна завершити розстановку поточного гравця.
        public bool CanEndArrangingCurrentPlayerShips =>
            Stage == GameStage.ArrangingShips && IsReadyForBattle(CurrentPlayer);

        public void EndArrangingCurrentPlayerShips()
        {
            if (!CanEndArrangingCurrentPlayerShips)
                return;

            if (!CanBeginBattle)
            {
                MoveToNextPlayer();
                return;
            }

            MoveToNextPlayer();
            ChangeStage(GameStage.Battle);
        }

        public bool CanBeginBattle =>
            Stage == GameStage.ArrangingShips
            && IsReadyForBattle(FirstPlayer) && IsReadyForBattle(SecondPlayer);

        // Постріл по полю суперника; зміна ходу та етапу за результатом.
        public void ShootTo(Point point)
        {
            if (Stage != GameStage.Battle)
                throw new InvalidOperationException();

            var shooter = CurrentPlayer;
            var shotResult = GetNextPlayer().Field.ShootTo(point);
            switch (shotResult)
            {
                case ShotResult.Hit:
                case ShotResult.Killed:
                    if (IsCurrentPlayerWin())
                    {
                        ShotCompleted?.Invoke(new ShotReport(shooter, shotResult));
                        ChangeStage(GameStage.Finished);
                    }
                    else
                    {
                        ShotCompleted?.Invoke(new ShotReport(shooter, shotResult));
                        ReadyToShoot?.Invoke();
                    }
                    break;
                case ShotResult.Miss:
                    MoveToNextPlayer();
                    ShotCompleted?.Invoke(new ShotReport(shooter, shotResult));
                    ReadyToShoot?.Invoke();
                    break;
                case ShotResult.Cancel:
                    return;
                default:
                    throw new InvalidOperationException();
            }
        }

        private Player CreatePlayer(string name)
        {
            var field = options.CreateField();
            foreach (var ship in options.CreateFleet())
                field.AddShip(ship);
            return new Player(name, field);
        }

        private void ChangeStage(GameStage stage)
        {
            this.stage = stage;
            StageChanged?.Invoke(stage);
        }

        private Player GetNextPlayer() => isFirstPlayerCurrent ? secondPlayer : firstPlayer;

        private void MoveToNextPlayer()
        {
            isFirstPlayerCurrent = !isFirstPlayerCurrent;
            CurrentPlayerChanged?.Invoke(CurrentPlayer);
        }

        private static bool IsReadyForBattle(Player player)
        {
            return player.Field.GetShipToPutOrNull() == null && !player.Field.GetConflictingPoints().Any();
        }

        private bool IsCurrentPlayerWin()
        {
            var nextPlayer = GetNextPlayer();
            return nextPlayer != null
                ? !nextPlayer.Field.HasAliveShips()
                : false;
        }
    }
}
