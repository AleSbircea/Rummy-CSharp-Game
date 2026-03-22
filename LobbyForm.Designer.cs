namespace RUMMY
{
    partial class LobbyForm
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
            this.LobbyLabel = new System.Windows.Forms.Label();
            this.listPlayers = new System.Windows.Forms.ListBox();
            this.ListLabel = new System.Windows.Forms.Label();
            this.btnStartGame = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LobbyLabel
            // 
            this.LobbyLabel.AutoSize = true;
            this.LobbyLabel.BackColor = System.Drawing.Color.Transparent;
            this.LobbyLabel.Font = new System.Drawing.Font("Algerian", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LobbyLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.LobbyLabel.Location = new System.Drawing.Point(956, 27);
            this.LobbyLabel.Name = "LobbyLabel";
            this.LobbyLabel.Size = new System.Drawing.Size(1246, 214);
            this.LobbyLabel.TabIndex = 0;
            this.LobbyLabel.Text = "Lobby Room";
            // 
            // listPlayers
            // 
            this.listPlayers.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.listPlayers.Font = new System.Drawing.Font("Times New Roman", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listPlayers.ForeColor = System.Drawing.Color.White;
            this.listPlayers.FormattingEnabled = true;
            this.listPlayers.ItemHeight = 54;
            this.listPlayers.Location = new System.Drawing.Point(1106, 854);
            this.listPlayers.Name = "listPlayers";
            this.listPlayers.Size = new System.Drawing.Size(833, 490);
            this.listPlayers.TabIndex = 1;
            this.listPlayers.SelectedIndexChanged += new System.EventHandler(this.listPlayers_SelectedIndexChanged);
            // 
            // ListLabel
            // 
            this.ListLabel.AutoSize = true;
            this.ListLabel.BackColor = System.Drawing.Color.Transparent;
            this.ListLabel.Font = new System.Drawing.Font("Times New Roman", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ListLabel.ForeColor = System.Drawing.Color.White;
            this.ListLabel.Location = new System.Drawing.Point(1120, 742);
            this.ListLabel.Name = "ListLabel";
            this.ListLabel.Size = new System.Drawing.Size(819, 109);
            this.ListLabel.TabIndex = 2;
            this.ListLabel.Text = "Players connected:";
            // 
            // btnStartGame
            // 
            this.btnStartGame.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnStartGame.Enabled = false;
            this.btnStartGame.Font = new System.Drawing.Font("Times New Roman", 25.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartGame.ForeColor = System.Drawing.Color.White;
            this.btnStartGame.Location = new System.Drawing.Point(2512, 1351);
            this.btnStartGame.Name = "btnStartGame";
            this.btnStartGame.Size = new System.Drawing.Size(271, 106);
            this.btnStartGame.TabIndex = 3;
            this.btnStartGame.Text = "START";
            this.btnStartGame.UseVisualStyleBackColor = false;
            this.btnStartGame.Click += new System.EventHandler(this.btnStartGame_Click);
            // 
            // LobbyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RUMMY.Properties.Resources.lobby_rummy;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(3030, 1541);
            this.Controls.Add(this.btnStartGame);
            this.Controls.Add(this.ListLabel);
            this.Controls.Add(this.listPlayers);
            this.Controls.Add(this.LobbyLabel);
            this.DoubleBuffered = true;
            this.Name = "LobbyForm";
            this.Text = "LobbyForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LobbyLabel;
        private System.Windows.Forms.ListBox listPlayers;
        private System.Windows.Forms.Label ListLabel;
        private System.Windows.Forms.Button btnStartGame;
    }
}