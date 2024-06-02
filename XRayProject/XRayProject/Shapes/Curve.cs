using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XRayProject.Shapes
{
    internal class Curve
    {
        private Bitmap curveImage;
        public Bitmap CruveImage { get => curveImage; }

        private Point location;
        public Point Location { get => location; set => location = value; }

        private int width;
        public int Width { get => width; set => width = value; }


        private int height;
        public int Height { get => height; set => height = value; }

        public int X { get => location.X; }
        public int Y { get => location.Y; }

        public Curve(Bitmap curveImage)
        {
            this.curveImage = curveImage;
        }
        public Curve(int x, int y, int width, int height)
        {
            location = new Point(x, y);
            this.width = width;
            this.height = height;
        }
    }
}
