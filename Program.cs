    namespace _20251118_AgregationDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Polyline polyline = new Polyline();

            polyline.AddPoint(new Point(1, 2));
            polyline.AddPoint(new Point(3, 4));
            polyline.AddPoint(new Point(5, 6));

            ConsoleViewer.Show(polyline);
        }
    }
}
