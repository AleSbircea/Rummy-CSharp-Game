using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace RUMMY
{ 
internal class Tile
    {
        protected string name;
        protected string colour;
       
        public Tile(string name, string colour) {
            this.name = name;
            this.colour = colour;
           
        }
        public string GetName()
        {
            return name;
        }
        public string GetColour()
        {
            return colour;
        }
        public virtual bool IsJoker()
        {
            return false;
        }
     
    }
}
