using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20251118_AgregationDemo
{
    public class ConsoleViewer
    {
        public static void Show(Polyline polyline)
        {
            for (int i = 0; i < polyline.Count; i++)
            {
                Point point = polyline.GetPoint(i);

                Console.WriteLine(point.ToString());
            }
        }
    }
}
