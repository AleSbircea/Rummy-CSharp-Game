using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RUMMY
{
    public partial class VictoryForm : Form
    {
        public VictoryForm(bool won, int myScore, List<string> othersData)
        {
            InitializeComponent();
            btnNewGame.BringToFront();
            btnExit.BringToFront();
            lblStatus.Text = won ? "YOU WON!" : "YOU LOST!";
            lblStatus.ForeColor = won ? Color.Green : Color.Red;
            lblScore.Text = "Your Score " + myScore.ToString();
            foreach (var info in othersData)
            {
                listOtherScores.Items.Add(info);
            }
        }
        private void btnNewGame_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry; 
            this.Close();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }

    
    }
}
