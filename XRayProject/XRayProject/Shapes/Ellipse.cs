using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XRayProject.Shapes
{
    internal class Ellipse
    {
        private Point location;
        public Point Location { get => location; set => location = value; }

        private int width;
        public int Width { get => width; set => width = value; }


        private int height;
        public int Height { get => height; set => height = value; }

        public int X { get => location.X; }
        public int Y { get => location.Y; }

        public Ellipse() { }
        public Ellipse(int x, int y, int width, int height)
        {
            location = new Point(x, y);
            this.width = width;
            this.height = height;
        }

        public bool WithinEllipse(int x, int y)
        {
            Point center = new Point(location.X + width / 2, location.Y + height / 2);
            int hotizontalRadius = width / 2;
            int verticalRadius = height / 2;

            bool withinEllipse = MathF.Pow(x - center.X, 2) / MathF.Pow(hotizontalRadius, 2) + MathF.Pow(y - center.Y, 2) / MathF.Pow(verticalRadius, 2) <= 1;
            return withinEllipse;
        }
    }
}
