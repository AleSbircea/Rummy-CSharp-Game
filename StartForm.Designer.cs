using System.Windows.Forms;

namespace RUMMY
{
    partial class StartForm : Form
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
            this.label_rummy = new System.Windows.Forms.Label();
            this.PanelStart = new System.Windows.Forms.Panel();
            this.buttonJoinRoom = new System.Windows.Forms.Button();
            this.buttonCreateRoom = new System.Windows.Forms.Button();
            this.PlayerNameBox = new System.Windows.Forms.TextBox();
            this.label_name = new System.Windows.Forms.Label();
            this.label_start = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.label_ip = new System.Windows.Forms.Label();
            this.PanelStart.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_rummy
            // 
            this.label_rummy.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label_rummy.AutoSize = true;
            this.label_rummy.BackColor = System.Drawing.Color.Transparent;
            this.label_rummy.Font = new System.Drawing.Font("Cooper Black", 100.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_rummy.ForeColor = System.Drawing.Color.Goldenrod;
            this.label_rummy.Location = new System.Drawing.Point(1084, 918);
            this.label_rummy.Name = "label_rummy";
            this.label_rummy.Size = new System.Drawing.Size(1234, 306);
            this.label_rummy.TabIndex = 1;
            this.label_rummy.Text = "RUMMY";
            this.label_rummy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PanelStart
            // 
            this.PanelStart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PanelStart.BackColor = System.Drawing.Color.Transparent;
            this.PanelStart.Controls.Add(this.buttonJoinRoom);
            this.PanelStart.Controls.Add(this.buttonCreateRoom);
            this.PanelStart.Controls.Add(this.PlayerNameBox);
            this.PanelStart.Controls.Add(this.label_name);
            this.PanelStart.Controls.Add(this.label_start);
            this.PanelStart.Location = new System.Drawing.Point(1160, 218);
            this.PanelStart.Name = "PanelStart";
            this.PanelStart.Size = new System.Drawing.Size(1055, 489);
            this.PanelStart.TabIndex = 2;
            // 
            // buttonJoinRoom
            // 
            this.buttonJoinRoom.BackColor = System.Drawing.Color.Indigo;
            this.buttonJoinRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.125F, System.Drawing.FontStyle.Bold);
            this.buttonJoinRoom.ForeColor = System.Drawing.Color.White;
            this.buttonJoinRoom.Location = new System.Drawing.Point(584, 294);
            this.buttonJoinRoom.Name = "buttonJoinRoom";
            this.buttonJoinRoom.Size = new System.Drawing.Size(405, 168);
            this.buttonJoinRoom.TabIndex = 4;
            this.buttonJoinRoom.Text = "JOIN ROOM";
            this.buttonJoinRoom.UseVisualStyleBackColor = false;
            this.buttonJoinRoom.Click += new System.EventHandler(this.buttonJoinRoom_Click);
            // 
            // buttonCreateRoom
            // 
            this.buttonCreateRoom.BackColor = System.Drawing.Color.Indigo;
            this.buttonCreateRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCreateRoom.ForeColor = System.Drawing.Color.White;
            this.buttonCreateRoom.Location = new System.Drawing.Point(59, 294);
            this.buttonCreateRoom.Name = "buttonCreateRoom";
            this.buttonCreateRoom.Size = new System.Drawing.Size(406, 168);
            this.buttonCreateRoom.TabIndex = 3;
            this.buttonCreateRoom.Text = "CREATE ROOM";
            this.buttonCreateRoom.UseVisualStyleBackColor = false;
            this.buttonCreateRoom.Click += new System.EventHandler(this.buttonCreateRoom_Click);
            // 
            // PlayerNameBox
            // 
            this.PlayerNameBox.BackColor = System.Drawing.Color.Firebrick;
            this.PlayerNameBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.PlayerNameBox.Font = new System.Drawing.Font("ROG Fonts", 16.125F, System.Drawing.FontStyle.Bold);
            this.PlayerNameBox.ForeColor = System.Drawing.Color.White;
            this.PlayerNameBox.Location = new System.Drawing.Point(291, 186);
            this.PlayerNameBox.Name = "PlayerNameBox";
            this.PlayerNameBox.Size = new System.Drawing.Size(652, 52);
            this.PlayerNameBox.TabIndex = 2;
            // 
            // label_name
            // 
            this.label_name.AutoSize = true;
            this.label_name.Font = new System.Drawing.Font("ROG Fonts", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_name.ForeColor = System.Drawing.Color.White;
            this.label_name.Location = new System.Drawing.Point(76, 186);
            this.label_name.Name = "label_name";
            this.label_name.Size = new System.Drawing.Size(209, 52);
            this.label_name.TabIndex = 1;
            this.label_name.Text = "NAME: ";
            // 
            // label_start
            // 
            this.label_start.AutoSize = true;
            this.label_start.BackColor = System.Drawing.Color.Firebrick;
            this.label_start.Font = new System.Drawing.Font("Stencil", 28.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_start.ForeColor = System.Drawing.Color.Goldenrod;
            this.label_start.Location = new System.Drawing.Point(276, 37);
            this.label_start.Name = "label_start";
            this.label_start.Size = new System.Drawing.Size(501, 89);
            this.label_start.TabIndex = 0;
            this.label_start.Text = "MENU START";
            this.label_start.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtIP
            // 
            this.txtIP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtIP.Font = new System.Drawing.Font("Times New Roman", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIP.ForeColor = System.Drawing.SystemColors.Window;
            this.txtIP.Location = new System.Drawing.Point(2861, 12);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(153, 39);
            this.txtIP.TabIndex = 3;
            this.txtIP.Text = "127.0.0.1";
            this.txtIP.TextChanged += new System.EventHandler(this.txtIP_TextChanged);
            // 
            // label_ip
            // 
            this.label_ip.AutoSize = true;
            this.label_ip.BackColor = System.Drawing.Color.Transparent;
            this.label_ip.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ip.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label_ip.Location = new System.Drawing.Point(2609, -4);
            this.label_ip.Name = "label_ip";
            this.label_ip.Size = new System.Drawing.Size(246, 55);
            this.label_ip.TabIndex = 4;
            this.label_ip.Text = "Server IP: ";
            // 
            // StartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImage = global::RUMMY.Properties.Resources.backroundphoto;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(3074, 1518);
            this.Controls.Add(this.label_ip);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.label_rummy);
            this.Controls.Add(this.PanelStart);
            this.DoubleBuffered = true;
            this.Name = "StartForm";
            this.Text = "StartForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.StartForm_Load);
            this.PanelStart.ResumeLayout(false);
            this.PanelStart.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Label label_rummy;
        private Panel PanelStart;
        private Label label_start;
        private Label label_name;
        private TextBox PlayerNameBox;
        private Button buttonCreateRoom;
        private Button buttonJoinRoom;
        private TextBox txtIP;
        private Label label_ip;
    }
}

