using Battleships.Game;
using System;
using System.Windows.Forms;

namespace Battleships.UI
{
    // ˜˜˜˜˜ ˜˜˜˜ ˜˜˜: ˜˜˜˜˜˜ ˜˜˜˜ ˜˜˜˜˜˜, ˜˜˜˜˜˜ ˜˜˜˜˜˜ ˜˜˜˜˜.
    public partial class FinishedControl : UserControl
    {
        private Match match;

        public FinishedControl()
        {
            InitializeComponent();
            playAgainButton.Text = "\u0413\u0440\u0430\u0442\u0438 \u0437\u043D\u043E\u0432\u0443";
        }

        // ˜˜˜˜˜˜ ˜˜˜˜˜˜ ˜˜˜˜ ˜˜ ˜˜˜˜˜ ˜˜˜˜˜˜˜˜˜.
        public void Configure(Match match)
        {
            if (this.match == null)
                playAgainButton.Click += PlayAgainButton_Click;

            this.match = match;
            RefreshView();
        }

        // Îíîâëþº ïîëÿ ï³ñëÿ çàâåðøåííÿ ìàò÷ó.
        public void RefreshView()
        {
            humanFieldControl.BindField(match.FirstPlayer.Field, false);
            botFieldControl.BindField(match.SecondPlayer.Field, false);
            UpdateWinnerText();
        }

        private void UpdateWinnerText()
        {
            if (match.FirstPlayer.Field.HasAliveShips())
                winnerLabel.Text = "\u0412\u0438 \u043F\u0435\u0440\u0435\u043C\u043E\u0433\u043B\u0438";
            else
                winnerLabel.Text = "\u041F\u0435\u0440\u0435\u043C\u0456\u0433 \u0431\u043E\u0442";
        }

        private void PlayAgainButton_Click(object sender, EventArgs e)
        {
            match.PlayAgain();
        }
    }
}
