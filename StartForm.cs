using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RUMMY

{
   
    public partial class StartForm : Form
    {
         private GameManager game;
        public StartForm()
        {
            InitializeComponent();
        }
        private void StartForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void CREATE_Click(object sender, EventArgs e)
        {
            string name=PlayerNameBox.Text;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please,enter your name!");
                return;
            }
            game = new GameManager(4, PlayerNameBox.Text);
            game.StartGame();
        }

        private void buttonCreateRoom_Click(object sender, EventArgs e)
        {
            string name = PlayerNameBox.Text;
            string serverIP = txtIP.Text.Trim();
            bool isHost = true;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your name!");
                return;
            }
            try
            {
             TcpClient client = new TcpClient(serverIP, 8888);
             if (client.Connected)
              {
                    StreamWriter writer = new StreamWriter(client.GetStream());
                    writer.WriteLine(name);
                    writer.Flush();
                    LobbyForm lobbyWindow = new LobbyForm(name, isHost, client); 
                    lobbyWindow.Show();
                    this.Hide();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Server error at {serverIP}: Check if RummyServer is running.");
            }
        }
        

        private void buttonJoinRoom_Click(object sender, EventArgs e)
        {
            string name = PlayerNameBox.Text;
            string serverIP = txtIP.Text.Trim();
            bool isHost = false;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your name!");
                return;
            }

            try
            {
                TcpClient client = new TcpClient(serverIP, 8888);

                if (client.Connected)
                {
                    MessageBox.Show("Connection successful! Enter the Lobby...");
                    StreamWriter writer = new StreamWriter(client.GetStream());
                    writer.WriteLine(name);
                    writer.Flush();
                    LobbyForm lobbyWindow = new LobbyForm(name, isHost, client);
                    lobbyWindow.Show();
                    this.Hide();
                }
            }
            catch
            {
                MessageBox.Show($"Could not connect to {serverIP}! Is the IP correct?");
            }
        }

        private void txtIP_TextChanged(object sender, EventArgs e)
        {

        }
    } 
   
}

   
