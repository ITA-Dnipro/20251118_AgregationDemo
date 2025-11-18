using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20251118_AgregationDemo
{
    public class Point : Figure2D
    {
        public Point(int x, int y)
            : base(x, y)
        {
            X = x;
            Y = y;
        }

        public override void Scale(double delta)
        {
        }
    }
}