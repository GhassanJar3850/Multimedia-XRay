using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XRayProject.Shapes
{
    internal class Triangle
    {
        private Point location;
        private int width;
        public int Width { get => width; set => width = value; }


        private int height;
        public int Height { get => height; set => height = value; }

        private bool flipped;

        public Point A
        {
            get
            {
                if (flipped) return location;
                return new Point(location.X + width / 2, location.Y);
            }
        }
        public Point B
        {
            get
            {
                if (flipped) return new Point(location.X + width,location.Y);
                return new Point(location.X, location.Y + height);
            }
        }
        public Point C
        {
            get
            {
                if (flipped) return new Point(location.X + width / 2, location.Y + height);
                return new Point(location.X + width, location.Y + height);
            }
        }
        public int Y { get => location.Y; }
        public int X { get => location.X; }

        public Triangle() { }

        public Triangle(int x, int y, int width, int height, bool flipped = false)
        {
            this.location = new Point(x, y);
            this.width = width;
            this.height = height;
            this.flipped = flipped;
        }

        public bool WithinTriangle(Point p)
        {
            double areaABC = Math.Abs(A.X * (B.Y - C.Y) + B.X * (C.Y - A.Y) + C.X * (A.Y - B.Y)) / 2.0;
            double areaPAB = Math.Abs(p.X * (A.Y - B.Y) + A.X * (B.Y - p.Y) + B.X * (p.Y - A.Y)) / 2.0;
            double areaPBC = Math.Abs(p.X * (B.Y - C.Y) + B.X * (C.Y - p.Y) + C.X * (p.Y - B.Y)) / 2.0;
            double areaPCA = Math.Abs(p.X * (C.Y - A.Y) + C.X * (A.Y - p.Y) + A.X * (p.Y - C.Y)) / 2.0;

            return areaABC == areaPAB + areaPBC + areaPCA;
        }
    }
}
