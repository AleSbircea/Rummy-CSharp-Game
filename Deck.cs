using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace RUMMY
{
    internal class Deck
    {
        private List<Tile> tiles = new List<Tile>();
        public Deck()
        {
            string[] colours = { "red", "blue", "yellow", "black" };
            foreach (string colour in colours)
            {
              for(int i = 0; i< 2; i++) { 
                for (int j = 1; j < 14; j++)
                {
                    Tile t = new Tile(j.ToString(), colour);
                    tiles.Add(t);
                }
              }
            }
            Tile j1= new Joker("red");
            Tile j2 = new Joker("black");
            tiles.Add(j1);
            tiles.Add(j2);

        }
        public int GetCount()
        {
            return tiles.Count;
        }

        public void Shuffle()
        {
            Random r = new Random();
            for(int i = tiles.Count-1; i > 0; i--)
            {
                int j= r.Next(i+1);
                Tile temp = tiles[i];
                tiles[i] = tiles[j];
                tiles[j] = temp;

            }
        }
        public Tile PickTrump()
        {
            if(GetCount() < 1)
            {
                return null;
            }
            Tile trumpTile = tiles[0];
            tiles.RemoveAt(0); 
            return trumpTile;
        }
        public List<Tile> DealHand()
        {
            if (GetCount() < 14)
            {
                return new List<Tile>();
            }
            List<Tile> hand=new List<Tile>();
            for(int i=0; i < 14; i++) { 
            
            Tile element = tiles[0];
            hand.Add(element);
            tiles.RemoveAt(0);  
            
            }
            return hand; 

        }
        public Tile DrawTile(){
            if (tiles.Count == 0)
            {
                return null;
            }
            Tile tile = tiles[0];
            tiles.RemoveAt(0);
            return tile;

        }



    }

    }


