using System.Linq;
using System.Windows.Forms;
using Battleships.Game;
using Battleships.Game.Entities;
using GridPoint = Battleships.Game.Entities.Point;

namespace Battleships.UI
{
    // Екран бою: поле гравця, туман війни на полі бота, статус ходу та останнього пострілу.
    public partial class BattleControl : UserControl
    {
        private Match match;
        private readonly Timer botThinkTimer;
        private ShotReport lastShotReport;

        public BattleControl()
        {
            InitializeComponent();
            ApplyLocalizedText();
            botThinkTimer = new Timer();
            botThinkTimer.Tick += BotThinkTimer_Tick;
        }

        private void ApplyLocalizedText()
        {
            turnLabel.Text = "\u0417\u0430\u0440\u0430\u0437 \u0445\u0456\u0434: \u2014";
            lastMoveLabel.Text = "\u041E\u0441\u0442\u0430\u043D\u043D\u0456\u0439 \u043F\u043E\u0441\u0442\u0440\u0456\u043B: \u2014";
        }

        public void Configure(Match match)
        {
            botThinkTimer.Stop();

            if (this.match == null)
            {
                botFieldControl.ClickOnPoint += HumanFieldControl_ClickOnPoint;
            }
            else
            {
                this.match.ReadyToShoot -= Match_ReadyToShoot;
                this.match.ShotCompleted -= Match_ShotCompleted;
            }

            this.match = match;
            match.ShotCompleted += Match_ShotCompleted;
            match.ReadyToShoot += Match_ReadyToShoot;

            humanFieldControl.BindField(match.FirstPlayer.Field, false);
            botFieldControl.BindField(match.SecondPlayer.Field, true);
            lastShotReport = null;
            RefreshStatus();
        }

        private void Match_ShotCompleted(ShotReport report)
        {
            lastShotReport = report;
            RefreshStatus();
        }

        private void RefreshStatus()
        {
            turnLabel.Text = GetTurnText();

            if (lastShotReport == null)
                lastMoveLabel.Text = "\u041E\u0441\u0442\u0430\u043D\u043D\u0456\u0439 \u043F\u043E\u0441\u0442\u0440\u0456\u043B: \u2014";
            else
                lastMoveLabel.Text = $"\u041E\u0441\u0442\u0430\u043D\u043D\u0456\u0439 \u043F\u043E\u0441\u0442\u0440\u0456\u043B: {GetShooterName(lastShotReport.Shooter)} \u2014 {GetShotResultText(lastShotReport.Result)}";
        }

        private string GetTurnText()
        {
            if (match.CurrentPlayer.Equals(match.FirstPlayer))
                return "\u0417\u0430\u0440\u0430\u0437 \u0445\u0456\u0434: \u043B\u044E\u0434\u0438\u043D\u0430";
            return "\u0417\u0430\u0440\u0430\u0437 \u0445\u0456\u0434: \u0431\u043E\u0442";
        }

        private string GetShooterName(Player shooter)
        {
            return shooter.Equals(match.FirstPlayer) ? "\u043B\u044E\u0434\u0438\u043D\u0430" : "\u0431\u043E\u0442";
        }

        private static string GetShotResultText(ShotResult result)
        {
            switch (result)
            {
                case ShotResult.Hit:
                    return "\u0412\u043B\u0443\u0447\u0430\u043D\u043D\u044F";
                case ShotResult.Killed:
                    return "\u0417\u043D\u0438\u0449\u0435\u043D\u043E";
                case ShotResult.Miss:
                    return "\u041F\u0440\u043E\u043C\u0430\u0445";
                default:
                    return "\u2014";
            }
        }

        // Стрільба по полю бота, коли хід людини.
        private void HumanFieldControl_ClickOnPoint(GridPoint point, MouseEventArgs args)
        {
            if (args.Button == MouseButtons.Left)
            {
                if (match.CurrentPlayer.Equals(match.FirstPlayer))
                    match.ShootTo(point);
            }
        }

        private void Match_ReadyToShoot()
        {
            RefreshStatus();

            var botPlayer = match.SecondPlayer;
            if (match.Stage != GameStage.Battle || !match.CurrentPlayer.Equals(botPlayer))
            {
                botThinkTimer.Stop();
                return;
            }

            var thinkSeconds = match.Options.BotThinkTime;
            if (thinkSeconds <= 0)
            {
                FireBotShot();
                return;
            }

            botThinkTimer.Interval = thinkSeconds * 1000;
            botThinkTimer.Stop();
            botThinkTimer.Start();
        }

        private void BotThinkTimer_Tick(object sender, System.EventArgs e)
        {
            botThinkTimer.Stop();
            FireBotShot();
        }

        private void FireBotShot()
        {
            if (match.Stage != GameStage.Battle || !match.CurrentPlayer.Equals(match.SecondPlayer))
                return;

            var shot = match.FirstPlayer.Field.GenerateRandomShot();
            match.ShootTo(shot);
        }
    }
}
