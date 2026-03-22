namespace RUMMY
{
    partial class GameTableForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameTableForm));
            this.panel_table = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelCloseTile = new System.Windows.Forms.Panel();
            this.ButtonBoard = new System.Windows.Forms.Button();
            this.btnDeck = new System.Windows.Forms.Button();
            this.label_trump = new System.Windows.Forms.Label();
            this.discardTile = new System.Windows.Forms.Button();
            this.panel_table.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_table
            // 
            this.panel_table.BackColor = System.Drawing.Color.BurlyWood;
            this.panel_table.BackgroundImage = global::RUMMY.Properties.Resources.rummy_rack;
            resources.ApplyResources(this.panel_table, "panel_table");
            this.panel_table.Controls.Add(this.panel1);
            this.panel_table.Name = "panel_table";
            this.panel_table.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint_1);
            this.panel_table.MouseCaptureChanged += new System.EventHandler(this.panel_table_MouseCaptureChanged);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.panelCloseTile);
            this.panel1.Name = "panel1";
            // 
            // panelCloseTile
            // 
            this.panelCloseTile.BackColor = System.Drawing.Color.Transparent;
            this.panelCloseTile.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            resources.ApplyResources(this.panelCloseTile, "panelCloseTile");
            this.panelCloseTile.Name = "panelCloseTile";
            // 
            // ButtonBoard
            // 
            this.ButtonBoard.BackColor = System.Drawing.Color.DarkCyan;
            resources.ApplyResources(this.ButtonBoard, "ButtonBoard");
            this.ButtonBoard.ForeColor = System.Drawing.Color.White;
            this.ButtonBoard.Name = "ButtonBoard";
            this.ButtonBoard.UseVisualStyleBackColor = false;
            this.ButtonBoard.Click += new System.EventHandler(this.ButtonBoard_Click);
            // 
            // btnDeck
            // 
            resources.ApplyResources(this.btnDeck, "btnDeck");
            this.btnDeck.Name = "btnDeck";
            this.btnDeck.UseVisualStyleBackColor = true;
            this.btnDeck.Click += new System.EventHandler(this.btnDeck_Click);
            // 
            // label_trump
            // 
            resources.ApplyResources(this.label_trump, "label_trump");
            this.label_trump.BackColor = System.Drawing.Color.White;
            this.label_trump.ForeColor = System.Drawing.Color.DarkCyan;
            this.label_trump.Name = "label_trump";
            this.label_trump.Click += new System.EventHandler(this.label1_Click);
            // 
            // discardTile
            // 
            this.discardTile.BackColor = System.Drawing.Color.MediumTurquoise;
            resources.ApplyResources(this.discardTile, "discardTile");
            this.discardTile.ForeColor = System.Drawing.Color.White;
            this.discardTile.Name = "discardTile";
            this.discardTile.UseVisualStyleBackColor = false;
            this.discardTile.Click += new System.EventHandler(this.discardTile_Click);
            // 
            // GameTableForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RUMMY.Properties.Resources.backround_gameroom;
            this.Controls.Add(this.discardTile);
            this.Controls.Add(this.label_trump);
            this.Controls.Add(this.btnDeck);
            this.Controls.Add(this.ButtonBoard);
            this.Controls.Add(this.panel_table);
            this.Name = "GameTableForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.GameTableForm_Load);
            this.panel_table.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_table;
        private System.Windows.Forms.Button ButtonBoard;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDeck;
        private System.Windows.Forms.Label label_trump;
        private System.Windows.Forms.Button discardTile;
        private System.Windows.Forms.Panel panelCloseTile;
    }
}