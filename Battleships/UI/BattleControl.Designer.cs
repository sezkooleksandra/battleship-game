namespace Battleships.UI
{
    partial class BattleControl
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
            this.statusPanel = new System.Windows.Forms.Panel();
            this.lastMoveLabel = new System.Windows.Forms.Label();
            this.turnLabel = new System.Windows.Forms.Label();
            this.humanFieldControl = new Battleships.UI.FieldControl();
            this.botFieldControl = new Battleships.UI.FieldControl();
            this.tableLayoutPanel.SuspendLayout();
            this.statusPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.ColumnCount = 3;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 450F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 450F));
            this.tableLayoutPanel.Controls.Add(this.statusPanel, 1, 0);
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
            // statusPanel
            // 
            this.statusPanel.Controls.Add(this.lastMoveLabel);
            this.statusPanel.Controls.Add(this.turnLabel);
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusPanel.Location = new System.Drawing.Point(454, 5);
            this.statusPanel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(292, 144);
            this.statusPanel.TabIndex = 2;
            // 
            // lastMoveLabel
            // 
            this.lastMoveLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lastMoveLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lastMoveLabel.Location = new System.Drawing.Point(0, 72);
            this.lastMoveLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lastMoveLabel.Name = "lastMoveLabel";
            this.lastMoveLabel.Size = new System.Drawing.Size(292, 72);
            this.lastMoveLabel.TabIndex = 1;
            this.lastMoveLabel.Text = "Last shot";
            this.lastMoveLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // turnLabel
            // 
            this.turnLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.turnLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.turnLabel.Location = new System.Drawing.Point(0, 0);
            this.turnLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.turnLabel.Name = "turnLabel";
            this.turnLabel.Size = new System.Drawing.Size(292, 72);
            this.turnLabel.TabIndex = 0;
            this.turnLabel.Text = "Turn";
            this.turnLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // humanFieldControl
            // 
            this.humanFieldControl.BackColor = System.Drawing.SystemColors.ControlDark;
            this.humanFieldControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.humanFieldControl.Location = new System.Drawing.Point(8, 162);
            this.humanFieldControl.Margin = new System.Windows.Forms.Padding(8);
            this.humanFieldControl.Name = "humanFieldControl";
            this.humanFieldControl.Size = new System.Drawing.Size(434, 446);
            this.humanFieldControl.TabIndex = 0;
            // 
            // botFieldControl
            // 
            this.botFieldControl.BackColor = System.Drawing.SystemColors.ControlDark;
            this.botFieldControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.botFieldControl.Location = new System.Drawing.Point(758, 162);
            this.botFieldControl.Margin = new System.Windows.Forms.Padding(8);
            this.botFieldControl.Name = "botFieldControl";
            this.botFieldControl.Size = new System.Drawing.Size(434, 446);
            this.botFieldControl.TabIndex = 1;
            // 
            // BattleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "BattleControl";
            this.Size = new System.Drawing.Size(1200, 923);
            this.tableLayoutPanel.ResumeLayout(false);
            this.statusPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.Label turnLabel;
        private System.Windows.Forms.Label lastMoveLabel;
        private FieldControl humanFieldControl;
        private FieldControl botFieldControl;
    }
}
