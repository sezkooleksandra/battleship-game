using Battleships.Game;
using Battleships.Game.Entities;
using System.Windows.Forms;

namespace Battleships.UI
{
    // Головне вікно: один матч і перемикання екранів за етапом гри.
    public partial class MainForm : Form
    {
        private Match match;

        public MainForm()
        {
            InitializeComponent();
            Text = "Морський бій";
            match = new Match();
            match.StageChanged += Match_OnStageChanged;

            ShowStartScreen();
        }

        private void Match_OnStageChanged(GameStage stage)
        {
            switch (stage)
            {
                case GameStage.ArrangingShips:
                    ShowArrangingShipsScreen();
                    break;
                case GameStage.Battle:
                    ShowBattleScreen();
                    break;
                case GameStage.Finished:
                    ShowFinishedScreen();
                    break;
                case GameStage.NotStarted:
                default:
                    ShowStartScreen();
                    break;
            }
        }

        private void ShowStartScreen()
        {
            HideScreens();
            startControl.Configure(match);
            startControl.Show();
        }

        private void ShowArrangingShipsScreen()
        {
            HideScreens();
            arrangingControl.Configure(match);
            arrangingControl.Show();
        }

        private void ShowBattleScreen()
        {
            HideScreens();
            battleControl.Configure(match);
            battleControl.Show();
        }

        private void ShowFinishedScreen()
        {
            HideScreens();
            finishedControl.Configure(match);
            finishedControl.Show();
        }

        private void HideScreens()
        {
            startControl.Hide();
            arrangingControl.Hide();
            battleControl.Hide();
            finishedControl.Hide();
        }
    }
}
