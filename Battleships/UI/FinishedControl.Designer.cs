namespace Battleships.UI
{
    partial class FinishedControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.winnerLabel = new System.Windows.Forms.Label();
            this.playAgainButton = new System.Windows.Forms.Button();
            this.humanFieldControl = new Battleships.UI.FieldControl();
            this.botFieldControl = new Battleships.UI.FieldControl();
            this.tableLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.ColumnCount = 3;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 450F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 450F));
            this.tableLayoutPanel.Controls.Add(this.winnerLabel, 1, 0);
            this.tableLayoutPanel.Controls.Add(this.playAgainButton, 1, 2);
            this.tableLayoutPanel.Controls.Add(this.humanFieldControl, 0, 1);
            this.tableLayoutPanel.Controls.Add(this.botFieldControl, 2, 1);
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.RowCount = 3;
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 154F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 462F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel.Size = new System.Drawing.Size(1200, 923);
            this.tableLayoutPanel.TabIndex = 0;
            // 
            // winnerLabel
            // 
            this.winnerLabel.AutoSize = true;
            this.winnerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.winnerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.winnerLabel.Location = new System.Drawing.Point(454, 0);
            this.winnerLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.winnerLabel.Name = "winnerLabel";
            this.winnerLabel.Size = new System.Drawing.Size(292, 154);
            this.winnerLabel.TabIndex = 0;
            this.winnerLabel.Text = "Winner";
            this.winnerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // playAgainButton
            // 
            this.playAgainButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.playAgainButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.playAgainButton.Location = new System.Drawing.Point(454, 734);
            this.playAgainButton.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.playAgainButton.Name = "playAgainButton";
            this.playAgainButton.Size = new System.Drawing.Size(292, 70);
            this.playAgainButton.TabIndex = 3;
            this.playAgainButton.Text = "Play again";
            this.playAgainButton.UseVisualStyleBackColor = true;
            // 
            // humanFieldControl
            // 
            this.humanFieldControl.BackColor = System.Drawing.SystemColors.ControlDark;
            this.humanFieldControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.humanFieldControl.Location = new System.Drawing.Point(6, 162);
            this.humanFieldControl.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.humanFieldControl.Name = "humanFieldControl";
            this.humanFieldControl.Size = new System.Drawing.Size(438, 446);
            this.humanFieldControl.TabIndex = 1;
            // 
            // botFieldControl
            // 
            this.botFieldControl.BackColor = System.Drawing.SystemColors.ControlDark;
            this.botFieldControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.botFieldControl.Location = new System.Drawing.Point(756, 162);
            this.botFieldControl.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.botFieldControl.Name = "botFieldControl";
            this.botFieldControl.Size = new System.Drawing.Size(438, 446);
            this.botFieldControl.TabIndex = 2;
            // 
            // FinishedControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FinishedControl";
            this.Size = new System.Drawing.Size(1200, 923);
            this.tableLayoutPanel.ResumeLayout(false);
            this.tableLayoutPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.Label winnerLabel;
        private System.Windows.Forms.Button playAgainButton;
        private FieldControl humanFieldControl;
        private FieldControl botFieldControl;
    }
}
