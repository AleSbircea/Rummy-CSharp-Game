using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RUMMY
{
    internal class GameManager
    {
        private List<Player> players;
        private Deck deck;
        private StackDiscard discard;
        private GameRules rules;
        private int currentPlayer;
        private bool firstTrick;
        private bool hasDrawn;
        private int startPlayer;
        private Tile trumpTile;
        private bool gameOver;
        private int winnerPlayer;
        public GameManager(int noPlayers,string playerName)
        {
            deck = new Deck();
            deck.Shuffle();
            discard = new StackDiscard();
            rules = new GameRules();
            players = new List<Player>();
            for (int i = 0; i < noPlayers; i++)
            {
                Player p = new Player();
                if (i == 0)
                {
                    p.SetName(playerName); 
                }
                else
                {
                    p.SetName("Player " + (i + 1));
                }
                players.Add(p);
            }
            currentPlayer = 0;
        }
        public Player GetCurrentPlayer()
        {
            return players[currentPlayer];
        }
        public List<Player> GetPlayers()
        {
            return this.players;
        }
        public void StartGame()
        {
            deck = new Deck();
            deck.Shuffle();  
            trumpTile = deck.PickTrump();
            firstTrick = true;
            hasDrawn = false;
            startPlayer = 0;
            currentPlayer = startPlayer;

            for (int i = 0; i < players.Count; i++)
            {
                int noTiles;
            
                if (i == startPlayer)
                {
                     noTiles = 15;
                }
                else
                { 
                     noTiles = 14; 
                }
                for(int j=0; j < noTiles; j++)
                {
                    Tile tile = deck.DrawTile();
                    players[i].AddTileToHand(tile);
                }
            }
            Tile firstTile = deck.DrawTile();
            discard.Push(firstTile);
          

        }
        public Tile GetTrumpTile()
        {
            return trumpTile;
        }
        public bool DrawFromDeck()
        {
            if ( !rules.CanDrawFromDeck(firstTrick, currentPlayer==startPlayer, hasDrawn) )
            {
                return false;
            }
            Tile tile= deck.DrawTile();
            if (tile == null)
            {
                return false;
            }
            players[currentPlayer].AddTileToHand(tile);
            hasDrawn = true;
            return true;
        }
        public bool DrawFromDiscard()
        {

            if (!rules.CanDrawFromDiscard(hasDrawn, discard))
            {
                return false;
            }
            Tile tile = discard.Pop();
            if (tile == null)
            {
                return false;
            }
            players[currentPlayer].AddTileToHand(tile);
            hasDrawn = true;
            return true;
        }
        private void AdvanceTurn()
        {
            currentPlayer++;
            if (currentPlayer >= players.Count)
            {
                currentPlayer = 0;
            }
            hasDrawn = false;
        }
        public bool Discard(Tile tile)
        {
            Tile tileInHand = players[currentPlayer].GetHand().Find(t =>
                t.GetName() == tile.GetName() && t.GetColour() == tile.GetColour());

            bool hasIt = (tileInHand != null);
            bool isStart = (currentPlayer == startPlayer);

            if (!rules.CanDiscard(hasDrawn, hasIt, isStart, firstTrick))
            {
                return false;
            }

            players[currentPlayer].RemoveTileFromHand(tileInHand);
            discard.Push(tileInHand);

            hasDrawn = false;
            if (isStart && firstTrick) firstTrick = false;
            AdvanceTurn();
            return true;
        }
        private bool CanCloseGame()
        {
            return players[currentPlayer].GetTable().IsValidTable();
        }

        public void CalculateScore()
        {
            for(int i=0; i< players.Count; i++)
            {
                if (players[i].HasTrump(trumpTile))
                {
                    players[i].AddScore(50);
                }
                if (i == winnerPlayer)
                {
                    players[i].AddScore(500);
                }
                else
                {
                    players[i].AddScore(-200);
                }
                if (trumpTile.GetName() == "1")
                {
                    if (i == winnerPlayer)
                    {
                        players[i].AddScore(1000);
                    }
                    else
                    {
                        players[i].AddScore(-400);
                    }
                }

                if (trumpTile.IsJoker())
                {
                    if (i == winnerPlayer)
                    {
                        players[i].AddScore(1500);
                    }
                    else
                    {
                        players[i].AddScore(-600);
                    }
                }
            }

        }        
        public bool CloseGame()
        {
            if (!CanCloseGame())
            {
                return false;
            }
            gameOver = true;
            winnerPlayer = currentPlayer; 
            CalculateScore();
            return true;
        }
        public bool IsGameOver()
        {
            return gameOver;
        }
        public int GetWinnerPlayer()
        {
            return winnerPlayer;
        }
    }
}
