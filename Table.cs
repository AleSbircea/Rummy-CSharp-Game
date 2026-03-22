using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

namespace RUMMY
{
    internal class Table
    {
        private List<List<Tile>> groups = new List<List<Tile>>();
        private Tile closeTile = null;

        //metoda pentru suită (exemplu: 123)
        public bool IsSet(List<Tile> set)
        {
            if (set.Count < 3 || set.Count > 4) return false;

            int jokerCount = 0;
            Tile reference = null;

            foreach (var t in set)
            {
                if (t.IsJoker())
                {
                    jokerCount++;
                    continue;
                }
                if (reference == null) reference = t;
            }
            if (jokerCount > 1) return false;
            HashSet<string> coloursUsed = new HashSet<string>();
            foreach (var tile in set)
            {
                if (tile.IsJoker()) continue;
                if (tile.GetName() != reference.GetName()) return false;
                if (coloursUsed.Contains(tile.GetColour())) return false;
                coloursUsed.Add(tile.GetColour());
            }
            return true;
        }
        //metoda pentru terță (exemplu: 111)
        public bool IsRun(List<Tile> run)
        {
            if (run.Count < 3) return false;
            List<Tile> normalTiles = new List<Tile>();
            int jokerCount = 0;

            foreach (Tile t in run)
            {
                if (t.IsJoker())
                    jokerCount++;
                else
                    normalTiles.Add(t);
            }
            if (jokerCount > 1) return false;
            if (normalTiles.Count > 0)
            {
                string firstColor = normalTiles[0].GetColour();
                foreach (Tile t in normalTiles)
                {
                    if (t.GetColour() != firstColor) return false;
                }
            }

            List<int> values = new List<int>();
            foreach (Tile t in normalTiles)
            {
                values.Add(int.Parse(t.GetName()));
            }
            values.Sort(); 
            for (int i = 0; i < values.Count - 1; i++)
            {
                if (values[i] == values[i + 1]) return false;
            }

            int totalGaps = 0;
            for (int i = 0; i < values.Count - 1; i++)
            {
                totalGaps += (values[i + 1] - values[i] - 1);
            }
            if (totalGaps <= jokerCount) return true;

            bool hasAce = false;
            bool hasThirteen = false;
            foreach (int v in values)
            {
                if (v == 1) hasAce = true;
                if (v == 13) hasThirteen = true;
            }

            if (hasAce && hasThirteen)
            {
                List<int> circularValues = new List<int>();
                foreach (int v in values)
                {
                    circularValues.Add(v == 1 ? 14 : v);
                }
                circularValues.Sort();

                int circularGaps = 0;
                for (int i = 0; i < circularValues.Count - 1; i++)
                {
                    circularGaps += (circularValues[i + 1] - circularValues[i] - 1);
                }

                if (circularGaps <= jokerCount) return true;
            }

            return false;
        }
        public bool IsValidGroup(List<Tile> group)
        {
            if (IsRun(group) || IsSet(group))
            {
                return true;
            }
            return false;

        }
        
        public void AddGroup(List<Tile> group)
        {
            if (IsValidGroup(group))
            {
                groups.Add(group);
            }
            else
            {
                throw new Exception("Invalid group/s!");
            }
        }
        public void SetCloseTile(Tile tile)
        {
            this.closeTile = tile;
        }

        public bool IsValidTable()
        {
            if (closeTile == null)
            {
                return false;
            }
            if (groups.Count == 0)
            {
                return false;
            }
            foreach (var group in groups)
                if (!IsValidGroup(group))
                    return false;

            return true;
        }
        public void ClearGroups()
        {
            groups.Clear();
        }

    }
}
