using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopPaint.Data.Geometry
{
    internal class Square : FigureToDrawBase
    {
        public float Side { get; set; }

        public float X { get; private set; }
        public float Y { get; private set; }

        public override bool ContainsPoint(PointF p)
        {
            float minX = this.X;
            float maxX = this.X + this.Side;
            float minY = this.Y;
            float maxY = this.Y + this.Side;
            return (p.X >= minX && p.X <= maxX) && (p.Y >= minY && p.Y <= maxY);
        }

        public override void DrawOnCanvas(Graphics g)
        {
            using (var brush = new SolidBrush(FillingColor))
            {
                using (var pen = new Pen(BorderColor, 2))
                {
                    var square = new RectangleF(Location.X, Location.Y, Side, Side);

                    g.FillRectangle(brush, square);
                    g.DrawRectangle(pen, square.X, square.Y, square.Width, square.Height);

                    DrawInnerText(g, square);
                }
            }
        }

        public override double GetArea()
        {
            throw new NotImplementedException();
        }

        public override double GetPerimeter()
        {
            throw new NotImplementedException();
        }
        public override PointF GetCenter()
        {
            return new PointF(Side / 2, Side / 2);
        }
    }
}
