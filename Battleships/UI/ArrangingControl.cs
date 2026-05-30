using Battleships.Game;
using Battleships.Game.Entities;
using GridPoint = Battleships.Game.Entities.Point;
using System.Linq;
using System.Windows.Forms;

namespace Battleships.UI
{
    // ??????????? ???????? ???????: ????? ?? ????, ????????? ???????????, ?????????? ?????.
    public partial class ArrangingControl : UserControl
    {
        private Match match;
        private Field subscribedField;
        private System.Action fieldUpdatedHandler;

        public ArrangingControl()
        {
            InitializeComponent();
            ApplyUiText();
        }

        private void ApplyUiText()
        {
            headerLabel.Text = "\u0420\u043E\u0437\u0441\u0442\u0430\u0432\u0442\u0435 \u0441\u0432\u0456\u0439 \u0444\u043B\u043E\u0442";
            randomArrangingButton.Text = "\u0412\u0438\u043F\u0430\u0434\u043A\u043E\u0432\u0430 \u0440\u043E\u0437\u0441\u0442\u0430\u043D\u043E\u0432\u043A\u0430";
            endArrangingButton.Text = "\u0413\u043E\u0442\u043E\u0432\u043E \u0434\u043E \u0431\u043E\u044E";
        }

        public void Configure(Match match)
        {
            if (this.match == null)
            {
                endArrangingButton.Click += EndArrangingButton_Click;
                randomArrangingButton.Click += RandomArrangingButton_Click;
                fieldControl.ClickOnPoint += FieldControl_ClickOnPoint;
            }

            this.match = match;
            BindToCurrentGame();
        }

        private void BindToCurrentGame()
        {
            if (subscribedField != null && fieldUpdatedHandler != null)
                subscribedField.Updated -= fieldUpdatedHandler;

            fieldControl.BindField(match.FirstPlayer.Field, false);
            fieldControl.SetSelectedShip(null);
            endArrangingButton.Enabled = match.CanEndArrangingCurrentPlayerShips;

            subscribedField = match.FirstPlayer.Field;
            fieldUpdatedHandler = () =>
            {
                endArrangingButton.Enabled = match.CanEndArrangingCurrentPlayerShips;
            };
            subscribedField.Updated += fieldUpdatedHandler;
        }

        // ???: ?????????/????????? ????????; ???: ????? ?????????.
        private void FieldControl_ClickOnPoint(GridPoint point, MouseEventArgs args)
        {
            if (args.Button == MouseButtons.Right)
            {
                fieldControl.SetSelectedShip(null);
                return;
            }

            if (args.Button == MouseButtons.Left)
            {
                var selectedShip = fieldControl.SelectedShip;
                if (selectedShip != null)
                {
                    if (selectedShip.GetPositionPoints().Contains(point))
                        match.CurrentPlayer.Field.ChangeShipDirection(selectedShip);
                    else
                        match.CurrentPlayer.Field.PutShip(selectedShip, point);
                    fieldControl.SetSelectedShip(null);
                    return;
                }

                var shipAt = match.CurrentPlayer.Field.GetShipsAt(point).FirstOrDefault();
                if (shipAt != null)
                {
                    fieldControl.SetSelectedShip(shipAt);
                    return;
                }

                var shipToPut = match.CurrentPlayer.Field.GetShipToPutOrNull();
                if (shipToPut != null)
                {
                    match.CurrentPlayer.Field.PutShip(shipToPut, point);
                    return;
                }
            }
        }

        private void RandomArrangingButton_Click(object sender, System.EventArgs e)
        {
            if (match.Stage != GameStage.ArrangingShips
                || !match.CurrentPlayer.Equals(match.FirstPlayer))
                return;

            var field = match.FirstPlayer.Field;
            if (field.ArrangeShipsAutomatically())
            {
                fieldControl.SetSelectedShip(null);
                return;
            }

            MessageBox.Show(
                "Не вдалося згенерувати розміщення кораблів",
                "",
                MessageBoxButtons.OK);
        }

        private void EndArrangingButton_Click(object sender, System.EventArgs e)
        {
            if (match.CurrentPlayer.Equals(match.FirstPlayer))
                match.EndArrangingCurrentPlayerShips();

            if (!match.CurrentPlayer.Equals(match.FirstPlayer))
            {
                if (match.CurrentPlayer.Field.ArrangeShipsAutomatically())
                    match.EndArrangingCurrentPlayerShips();
                    
            }
        }
    }
}
