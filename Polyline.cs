using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20251118_AgregationDemo
{
    public class Polyline
    {
        #region Private data

        private Point[] _points;
        private int _count = 0;

        #endregion

        public const int DEFAUL_CAPACITY = 10;

        public Polyline(int capacity = DEFAUL_CAPACITY)
        {
            _points = new Point[capacity];
        }

        // Create
        public void AddPoint(Point point)
        {
            if (_count >= _points.Length)
            {
                Array.Resize(ref _points, _points.Length * 2);
            }

            _points[_count++] = point;
        }

        // Read
        public Point GetPoint(int index)
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }

            return _points[index];
        }

        public int Count
        {
            get
            {
                return _count;
            }
        }
    }
}