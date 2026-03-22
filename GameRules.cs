using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RUMMY
{
    internal class GameRules
    {
        public bool CanDrawFromDeck(bool firstTrick, bool isStartPlayer, bool hasDrawn)
        {
            if(firstTrick && isStartPlayer) return false;
            if (hasDrawn) return false;
            return true;
        }
        public bool CanDrawFromDiscard(bool hasDrawn, StackDiscard discard)
        {
            if (discard.Count() <=1) return false;
            if (hasDrawn)
            {
                return false;
            }
            else return true;

        }
        public bool CanDiscard(bool hasDrawn, bool tileInHand, bool isStartPlayer, bool firstTrick)
        {
            if (firstTrick && isStartPlayer)
            {
                return tileInHand;
            }
            if (!hasDrawn )
            {
                return false;
            }
            if (!tileInHand)
            {
                return false;
            }
            return true;
        }

    }
}
