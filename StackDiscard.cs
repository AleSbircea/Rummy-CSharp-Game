using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace RUMMY
{
    internal class StackDiscard
    {
       private Stack<Tile> stack = new Stack<Tile>();

        public StackDiscard()
        {
        }

        public void Push(Tile tile)
        {
            stack.Push(tile);

        }
        public Tile Pop()
        {
            if (stack.Count == 0) return null;
            else return stack.Pop();

        }
        public Tile Peek()
        {
            if (stack.Count == 0) return null;
            else return stack.Peek();

        }
        public int Count()
        {
            return stack.Count;
        }
        public void Clear()
        {
            stack.Clear();
        }
    }
}
