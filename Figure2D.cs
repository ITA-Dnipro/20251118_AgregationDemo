using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20251118_AgregationDemo
{
    public abstract class Figure2D
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Figure2D(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Move(int dx, int dy)
        {
            X += dx;
            Y += dy;
        }

        public abstract void Scale(double delta);

        public virtual void MoveVirt(int dx, int dy)
        {
            X += dx;
            Y += dy;
        }

        override public string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}