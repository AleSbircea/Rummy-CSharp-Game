using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RUMMY
{
    public partial class GameTableForm : Form
    {
        bool isDragging = false;
        Point clickOffset;
        private Button thrownTile = null;
        private GameManager gameManager;
        private Button lastTileDown = null;
        private Button selectedTile = null;
        private Label lblScore;
        private TcpClient networkClient;
        private string initialData;
        private int playerIndex;
        private int totalPlayers;
        private StreamReader reader;
        private StreamWriter writer;
        public GameTableForm(string startData, TcpClient client, int myIndex, int playersCount)
        {
            InitializeComponent();
            this.networkClient = client;
            this.playerIndex = myIndex;
            this.totalPlayers = playersCount;
            this.initialData = startData;
            this.DoubleBuffered = true;

            gameManager = new GameManager(4, "Player " + (myIndex + 1));
            lblScore = new Label();
            lblScore.Text = "Score: 0";
            lblScore.ForeColor = Color.White;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Verdana", 14, FontStyle.Bold);
            lblScore.Location = new Point(20, 20);
            lblScore.AutoSize = true;
            this.Controls.Add(lblScore);
            string[] tiles = startData.Split('|');
            this.reader = new StreamReader(networkClient.GetStream());
            this.writer = new StreamWriter(networkClient.GetStream()) { AutoFlush = true };
            btnDeck.Enabled = false;
            discardTile.Enabled = false;
            if(this.playerIndex == 0)
    {
                btnDeck.Enabled = true;
            }
            Task.Run(() => ListenFromServer());
            if (tiles.Length >= 3)
            {
                string valueTrump = tiles[1];
                string colourTrump = tiles[2];
                label_trump.Text = $"Trump: {tiles[1]} {tiles[2]}";
                Tile trumpTile = new Tile(valueTrump, colourTrump);
            }
         
        }

      
        private void tablePanel_Paint(object sender, PaintEventArgs e)
        {

        }
        private void ShowMyTiles(string[] allTiles)
        {
            panel1.Controls.Clear();
            int dataStartIndex = 4;
            int skipTiles = (playerIndex == 0) ? 0 : 15 + (playerIndex - 1) * 14;
            int countToTake = (playerIndex == 0) ? 15 : 14;

            for (int i = 0; i < countToTake; i++)
            {
                int cursor = dataStartIndex + (skipTiles + i) * 2;
                if (cursor + 1 < allTiles.Length)
                {
                    string name = allTiles[cursor];
                    string color = allTiles[cursor + 1];

                    Tile t = new Tile(name, color);
                    gameManager.GetCurrentPlayer().AddTileToHand(t);
                    Button btn = CreateVisualTile(t, 20 + (i * 75), 20);
                    panel1.Controls.Add(btn);
                }
            }
        }
        private void Tile_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                thrownTile = (Button)sender;
                clickOffset = new Point(e.X, e.Y);
                thrownTile.BringToFront();
            }
        }

        private void Tile_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && thrownTile != null)
            {
                Point mouseInForm = this.PointToClient(Cursor.Position);
                Point targetInParent = thrownTile.Parent.PointToClient(Cursor.Position);
                thrownTile.Left = targetInParent.X - clickOffset.X;
                thrownTile.Top = targetInParent.Y - clickOffset.Y;
            }
        }

        private void Tile_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDragging || thrownTile == null) return;
            isDragging = false;
            selectedTile = thrownTile;
            Button btn = thrownTile;
            thrownTile = null;
            Point screenPoint = Cursor.Position;
            Point formPoint = this.PointToClient(screenPoint);
            if (panelCloseTile.Bounds.Contains(formPoint))
            {
                btn.Parent = panelCloseTile;
                btn.Parent = panelCloseTile;
                    btn.Location = new Point((panelCloseTile.Width - btn.Width) / 2,
                                             (panelCloseTile.Height - btn.Height) / 2);
                
                btn.BringToFront();
                btn.Visible = true;
            }
            else if (panel1.Bounds.Contains(formPoint))
            {
                if (btn.Parent != panel1)
                {
                    btn.Parent = panel1;
                }
                btn.Location = panel1.PointToClient(screenPoint);
                btn.BringToFront();
            }
            selectedTile = btn;
        }
        private void GameTableForm_Load(object sender, EventArgs e)
        {

            Player p = gameManager.GetCurrentPlayer();
            List<Tile> playerHand = p.GetHand();
            string[] tiles = initialData.Split('|');
            Tile trumpData = new Tile(tiles[1], tiles[2]);
            ShowMyTiles(tiles);

            int xPos = 20;
            int yPos = 20;

            foreach (Tile t in playerHand)
            {
                Button btn = CreateVisualTile(t, xPos, yPos);
                panel1.Controls.Add(btn);
                btn.BringToFront();
                xPos += 75;
            }
            Tile trueTrump = gameManager.GetTrumpTile();
            string[] tilesArray = initialData.Split('|');
            if (tilesArray.Length >= 3)
            {
                Tile tempTrump = new Tile(tilesArray[1], tilesArray[2]);
                Button btnTrump = CreateVisualTile(tempTrump, 710, 100, false);

                if (btnTrump != null)
                {
                    btnTrump.Name = "TrumpTile";
                    this.Controls.Add(btnTrump);
                    btnTrump.BringToFront();
                }
            }

        }
        private Button CreateVisualTile(Tile t, int x, int y, bool isInteractive = true)
        {
            if (t == null) return null;

            Button visualTile = new Button();
            visualTile.Tag = t;
            visualTile.Size = new Size(100, 125);
            visualTile.Location = new Point(x, y);
            visualTile.Text = t.GetName();
            visualTile.BackColor = Color.Ivory;
            visualTile.ForeColor = GetColorForTile(t.GetColour());
            visualTile.Font = new Font("Verdana", 18, FontStyle.Bold);
            visualTile.FlatStyle = FlatStyle.Flat;
            visualTile.FlatAppearance.BorderSize = 2;
            visualTile.FlatAppearance.BorderColor = Color.FromArgb(200, 190, 170);

            if (isInteractive)
            {
                visualTile.MouseDown += Tile_MouseDown;
                visualTile.MouseMove += Tile_MouseMove;
                visualTile.MouseUp += Tile_MouseUp;
                visualTile.Cursor = Cursors.Hand;
            }
            else
            {
                visualTile.Cursor = Cursors.Default;
            }

            return visualTile;
        }

        private Color GetColorForTile(string colorName)
        {
           
            switch (colorName.ToLower())
            {
                case "red": return Color.Red;
                case "blue": return Color.Blue;
                case "black": return Color.Black;
                case "yellow": return Color.Gold;
                default: return Color.DeepPink;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }
        private void ButtonBoard_Click(object sender, EventArgs e)
        {
            List<Button> formations = new List<Button>();
            Button closeBtn = null;
            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn.Tag is Tile && btn.Name != "TrumpTile")
                {
                    if (panelCloseTile.Bounds.IntersectsWith(btn.Bounds))
                    {
                        closeBtn = btn;
                        break;
                    }
                }
            }

            if (closeBtn == null)
            {
                foreach (Control c in panel1.Controls)
                {
                    if (c is Button btn && btn.Tag is Tile)
                    {
                        Rectangle globalBounds = new Rectangle(panel1.Left + btn.Left, panel1.Top + btn.Top, btn.Width, btn.Height);
                        if (panelCloseTile.Bounds.IntersectsWith(globalBounds))
                        {
                            closeBtn = btn;
                            break;
                        }
                    }
                }
            }

            if (closeBtn == null)
            {
                MessageBox.Show("Error: You must put a tile in the closing slot!");
                return;
            }
            foreach (Control c in panel1.Controls)
            {
                if (c is Button btn && btn.Tag is Tile && btn != closeBtn)
                {
                    formations.Add(btn);
                }
            }

            if (formations.Count == 0) return;
            formations.Sort((a, b) => {
                if (Math.Abs(a.Top - b.Top) < 30) return a.Left.CompareTo(b.Left);
                return a.Top.CompareTo(b.Top);
            });
            Player p = gameManager.GetCurrentPlayer();
            Table table = p.GetTable();
            table.ClearGroups();
            table.SetCloseTile((Tile)closeBtn.Tag);

            List<Tile> currentGroup = new List<Tile>();
            for (int i = 0; i < formations.Count; i++)
            {
                currentGroup.Add((Tile)formations[i].Tag);
                bool isLast = (i == formations.Count - 1);

                if (isLast || formations[i + 1].Left - formations[i].Left > 115 || Math.Abs(formations[i + 1].Top - formations[i].Top) > 30)
                {
                    try
                    {
                        table.AddGroup(new List<Tile>(currentGroup));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Invalid group: " + GetGroupNames(currentGroup) + "\nRule broken: " + ex.Message);
                        return;
                    }
                    currentGroup.Clear();
                }
            }
            List<Tile> handBackup = p.GetHand();
            foreach (var btn in formations)
            {
                p.RemoveTileFromHand((Tile)btn.Tag);
            }
            p.RemoveTileFromHand((Tile)closeBtn.Tag);

            if (gameManager.CloseGame())
            {
                this.Hide();
                Player winner = gameManager.GetCurrentPlayer();
                int myScore = winner.GetScore();
                if (writer != null)
                {
                    writer.WriteLine($"GAME_OVER|{winner.GetName()}|{myScore}");
                    writer.Flush();
                }
                List<string> othersData = new List<string>();
                foreach (var player in gameManager.GetPlayers())
                {
                    if (player != winner)
                    {
                        othersData.Add(player.GetName() + ": " + player.GetScore() + " points");
                    }
                }
                using (VictoryForm victoryScreen = new VictoryForm(true, myScore, othersData))
                {
                    var result = victoryScreen.ShowDialog();
                    if (result == DialogResult.Retry)
                    {
                        Application.Restart(); 
    }
                    }

                this.Close();
            }
            else
            {
                foreach (var tile in handBackup)
                {
                    if (!p.GetHand().Contains(tile))
                        p.AddTileToHand(tile);
                }
                MessageBox.Show("The board is not valid! Check if you formed the groups correctly.", "Error");
            }
                
        }
        private string GetGroupNames(List<Tile> group)
        {
            string names = "";
            for (int i = 0; i < group.Count; i++)
            {
                names += group[i].GetName() + (i < group.Count - 1 ? ", " : "");
            }
            return names;
        }
        private void btnDeck_Click(object sender, EventArgs e)
        {
            if (gameManager.DrawFromDeck())
            {
                writer.WriteLine($"DRAW_TILE|{playerIndex}");
                writer.Flush();
                Player p = gameManager.GetCurrentPlayer();
                Tile newTile = p.GetHand()[p.GetHand().Count - 1];
                int xNew = 20 + (panel1.Controls.Count % 12) * 65;
                Button btn = CreateVisualTile(newTile, xNew, 110);
                panel1.Controls.Add(btn);
                btn.BringToFront();
                btnDeck.Enabled = false;   
                discardTile.Enabled = true;
            }
            else
            {
                MessageBox.Show("You can't draw a tile now! It's not your turn.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void PickUpFromBottom_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            Tile tileDown= (Tile)btn.Tag;
            if (gameManager.DrawFromDiscard())
            {
                gameManager.GetCurrentPlayer().AddTileToHand(tileDown);
                writer.WriteLine($"PICKUP|{playerIndex}");
                writer.Flush();
                Console.WriteLine("The tile was taken.");
                btn.Click -= PickUpFromBottom_Click;
                btn.MouseDown += Tile_MouseDown;
                btn.MouseMove += Tile_MouseMove;
                btn.MouseUp += Tile_MouseUp;
                this.Controls.Remove(btn);
                panel1.Controls.Add(btn);
                btn.Location = new Point(panel1.Controls.Count * 65, 160);
                lastTileDown = null;
                btnDeck.Enabled = false;
                discardTile.Enabled = true;
            }
            else
            {
                MessageBox.Show("You can't take the bottom tile now!");
            }
        }
        private void discardTile_Click(object sender, EventArgs e)
        {
            if (selectedTile != null)
            {
                Tile tileData = (Tile)selectedTile.Tag;
                if (gameManager.Discard(tileData))
                {
                    writer.WriteLine($"DISCARD|{playerIndex}|{tileData.GetName()}|{tileData.GetColour()}");
                    writer.Flush();
                    discardTile.Enabled = false;
                    if (lastTileDown != null)
                    {
                        lastTileDown.Click -= PickUpFromBottom_Click;
                        lastTileDown.BackColor = Color.Silver;
                    }
                    selectedTile.MouseDown -= Tile_MouseDown;
                    selectedTile.MouseMove -= Tile_MouseMove;
                    selectedTile.MouseUp -= Tile_MouseUp;
                    selectedTile.Parent.Controls.Remove(selectedTile);
                    this.Controls.Add(selectedTile);
                    selectedTile.Location = new Point(200, 350);
                    selectedTile.BringToFront();
                    lastTileDown = selectedTile;
                    selectedTile.Click += PickUpFromBottom_Click;
                    selectedTile = null;
                }
                else
                {
                    MessageBox.Show("You can't throw now!");
                }
            }
        }
        private async void ListenFromServer()
        {
            try
            {
                while (networkClient.Connected)
                {
                    string message = await reader.ReadLineAsync();
                    if (string.IsNullOrEmpty(message)) break;

                    string[] parts = message.Split('|');
                    string command = parts[0];

                    this.Invoke((MethodInvoker)delegate {
                        ProcessCommand(command, parts);
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Reception error: " + ex.Message);
            }
        }

        private void ProcessCommand(string command, string[] parts)
        {
            switch (command)
            {
                case "DRAW_TILE":
                    int drawingPlayer = int.Parse(parts[1]);
                    if (drawingPlayer != this.playerIndex)
                    {
                        this.Invoke((MethodInvoker)delegate {
                            lblScore.Text = $"Player {drawingPlayer + 1} drew a tile.";
                        }); 
                    }
                    break;
                case "DISCARD":
                    int whoDiscarded = int.Parse(parts[1]);
                    string tileVal = parts[2];
                    string tileCol = parts[3];

                    this.Invoke((MethodInvoker)delegate
                    {
                        Tile t = new Tile(tileVal, tileCol);
                        if (lastTileDown != null)
                        {
                            lastTileDown.Parent.Controls.Remove(lastTileDown);
                            lastTileDown.Dispose();
                        }
                        Button btn = CreateVisualTile(t, 200, 350, true);
                        this.Controls.Add(btn);
                        btn.BringToFront();
                        btn.Click += PickUpFromBottom_Click;
                        lastTileDown = btn;
                       
                        int nxt = (whoDiscarded + 1) % this.totalPlayers;
                        if (this.playerIndex == nxt)
                        {
                            btnDeck.Enabled = true;
                            lblScore.Text = "It is your turn!";
                        }
                        else
                        {
                            btnDeck.Enabled = false;
                            lblScore.Text = $"Player turn {nxt + 1}";
                        }
                    });
                    break;
                case "PICKUP":
                    int whoPickedUp = int.Parse(parts[1]);
                    if (whoPickedUp != this.playerIndex)
                    {
                        this.Invoke((MethodInvoker)delegate {
                            if (lastTileDown != null)
                            {
                                this.Controls.Remove(lastTileDown);
                                lastTileDown.Dispose();
                                lastTileDown = null;
                            }
                            lblScore.Text = $"Player {whoPickedUp + 1} took the tile from the table.";
                        });
                    }
                    break;

                case "GAME_OVER":
                    string winnerName = parts[1];
                    int winnerScore = int.Parse(parts[2]);
                    this.Hide();
                    using (VictoryForm victoryScreen = new VictoryForm(false, 0, new List<string> { $"{winnerName} won with {winnerScore} points!" }))
                    {
                        var result = victoryScreen.ShowDialog();
                        if (result == DialogResult.Retry)
                        {
                            Application.Restart();
                        }
                    }
                    this.Close();
                    break;
            }
        }
        private void UpdateDiscardTile(Tile t)
        {
            this.Invoke((MethodInvoker)delegate {
                if (lastTileDown != null)
                {
                    lastTileDown.BackColor = Color.Silver;
                    lastTileDown.Enabled = false;
                }
                int xPos = discardTile.Location.X + discardTile.Width + 20;
                int yPos = discardTile.Location.Y;

                Button btn = CreateVisualTile(t, xPos, yPos, true);
                btn.BackColor = Color.Ivory;
                btn.ForeColor = GetColorForTile(t.GetColour());
                this.Controls.Add(btn);
                btn.BringToFront(); 
                btn.Click += PickUpFromBottom_Click;
                lastTileDown = btn;
            });
        }
        private void panel_table_ControlRemoved(object sender, ControlEventArgs e)
        {

        }

        private void panel_table_MouseCaptureChanged(object sender, EventArgs e)
        {

        }
    }
}
