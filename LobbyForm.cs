using System;
using System.Collections.Generic; 
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace RUMMY
{
    public partial class LobbyForm : Form
    {
        private string playerName;
        private bool isHost;
        private TcpClient _client;
        private TcpClient networkClient;
        private StreamWriter writer;
        private int myPlayerIndex = 0;
        private bool isGameRunning = false;
        public LobbyForm(string playerName, bool isHost, TcpClient client)
        {
            InitializeComponent();
            this.playerName = playerName;
            this.isHost = isHost;
            this._client = client;
            this.writer = new StreamWriter(_client.GetStream());
            this.writer.AutoFlush = true; 
            listPlayers.Items.Add(this.playerName + " - YOU");
            btnStartGame.Enabled = isHost;
            Task.Run(() => ListenForPlayers());
        }
        private async void ListenForPlayers()
        {
            try
            {
                StreamReader reader = new StreamReader(_client.GetStream());
                while (_client.Connected && !isGameRunning)
                {
                    string message = await reader.ReadLineAsync();
                    if (string.IsNullOrEmpty(message)) break;
                    if (message.StartsWith("YOUR_ID|"))
                    {
                        string[] parts = message.Split('|');
                        this.myPlayerIndex = int.Parse(parts[1]);
                        this.Invoke((MethodInvoker)delegate {
                            this.Text = $"Lobby - Jucător {myPlayerIndex + 1}";
                        });
                    }
                   
                    else if (message.StartsWith("NEW_PLAYER|"))
                    {
                        string newName = message.Split('|')[1];
                        this.Invoke((MethodInvoker)delegate {
                            if (!listPlayers.Items.Contains(newName) && !listPlayers.Items.Contains(newName + " - YOU"))
                            {
                                listPlayers.Items.Add(newName);
                            }
                        });
                    } 
                    else if (message.StartsWith("PLAYER_LIST|"))
                    {
                        string[] parts = message.Split('|');
                        this.Invoke((MethodInvoker)delegate {
                            listPlayers.Items.Clear();
                            for (int i = 1; i < parts.Length; i++)
                            {
                                string suffix = (i - 1 == myPlayerIndex) ? " - YOU" : "";
                                listPlayers.Items.Add(parts[i] + suffix);
                            }
                        });
                    }
                    else if (message.StartsWith("START_GAME|"))
                    {
                        isGameRunning = true; 
                        string[] parts = message.Split('|');
                        int actualPlayersCount = int.Parse(parts[3]);

                        this.Invoke((MethodInvoker)delegate {
                            GameTableForm gameTable = new GameTableForm(message, this._client, this.myPlayerIndex, actualPlayersCount);
                            gameTable.Show();
                            this.Hide();
                        });
                    }
                }
            }
            catch (Exception ex) { }
        }
        private void listPlayers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            try
            {
                Deck deck = new Deck();
                deck.Shuffle();
                Tile trump = deck.PickTrump();

                StringBuilder sb = new StringBuilder();
                int count = listPlayers.Items.Count;
                sb.Append($"START_GAME|{trump.GetName()}|{trump.GetColour()}|{count}");

                while (deck.GetCount() > 0)
                {
                    Tile t = deck.DrawTile();
                    sb.Append($"|{t.GetName()}|{t.GetColour()}");
                }

                writer.WriteLine(sb.ToString());
                writer.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
