using System;
using System.Windows.Forms;
using Battleships.Game;

namespace Battleships.UI
{
    // Стартовий екран: кнопка запуску нового матчу.
    public partial class StartControl : UserControl
    {
        private Match match;

        public StartControl()
        {
            InitializeComponent();
            ApplyUiText();
        }

        private void ApplyUiText()
        {
            startButton.Text = "\u041F\u043E\u0447\u0430\u0442\u0438 \u0433\u0440\u0443";
            label1.Text =
                "\u041B\u0430\u0441\u043A\u0430\u0432\u043E \u043F\u0440\u043E\u0441\u0438\u043C\u043E \u0434\u043E \u0433\u0440\u0438 \u00AB\u041C\u043E\u0440\u0441\u044C\u043A\u0438\u0439 \u0431\u0456\u0439\u00BB\r\n\r\n" +
                "\u0420\u043E\u0437\u0441\u0442\u0430\u0432\u0442\u0435 \u0444\u043B\u043E\u0442 \u0456 \u043F\u0435\u0440\u0435\u043C\u0430\u0433\u0430\u0439\u0442\u0435 \u0431\u043E\u0442\u0430.\r\n\r\n" +
                "\u041D\u0430\u0442\u0438\u0441\u043D\u0456\u0442\u044C \u043A\u043D\u043E\u043F\u043A\u0443 \u0432\u043D\u0438\u0437\u0443, \u0449\u043E\u0431 \u043F\u043E\u0447\u0430\u0442\u0438.";
        }

        // Підключає матч і обробник кнопки «Почати гру» (один раз).
        public void Configure(Match match)
        {
            if (this.match != null)
                return;

            this.match = match;
            startButton.Click += StartButton_Click;
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            match.Start("Human", "Bot");
        }
    }
}
