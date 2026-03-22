using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace RUMMY
{
    internal class Joker : Tile
    {
        public Joker(string colour) : base("Joker", colour)
        {

        }
        public  override bool IsJoker()
        {
            return true;
        }
    }
}
