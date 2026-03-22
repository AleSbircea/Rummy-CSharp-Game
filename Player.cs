using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace RUMMY
{
    internal class Player
    {
        private string name;
        private List<Tile> hand;
        private Table table;
        private int score;
      

        public Player()
        {
            name = "Unknown";
            hand=new List<Tile>();
            table=new Table();
            score = 0;
           
        }
        public void SetName(string name)
        {
            this.name = name;
        }

        public string GetName()
        {
            return this.name;
        }
        public void AddTileToHand(Tile tile)
        {
            hand.Add(tile);
        }
        public void RemoveTileFromHand(Tile tile)
        {
            hand.Remove(tile);

        }
        public List<Tile> GetHand()
        {
            return new List<Tile>(hand);
        }
        public Table GetTable()
        {
            return table;
        }
        public int HandCount()
        {
            return hand.Count;
        }
        public bool HasTrump(Tile trump)
        {
            foreach (Tile tile in hand)
            {
                if (tile.GetName() == trump.GetName() && tile.GetColour() == trump.GetColour()) 
                { 
                    return true;
                }
                 
            }
            return false;
        }
        public void AddScore(int points)
        {
            score += points;

        }
        public int GetScore()
        {
            return score;
        }

    }
}
