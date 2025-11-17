using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopPaint.Data.Geometry
{
    internal class Rectangle : FigureToDrawBase
    {
        public float Width { get; set; }
        public float Height { get; set; }
        public float X { get; private set; }
        public float Y { get; private set; }

        public override bool ContainsPoint(PointF p)
        {
            float minX = this.X;
            float maxX = this.X + this.Width;
            float minY = this.Y;
            float maxY = this.Y + this.Height;
            return (p.X >= minX && p.X <= maxX) && (p.Y >= minY && p.Y <= maxY);
        }

        public override void DrawOnCanvas(Graphics g)
        {
            using (var brush = new SolidBrush(FillingColor))
            {
                using (var pen = new Pen(BorderColor, 2))
                {
                    var rect = new RectangleF(Location.X, Location.Y, Width, Height);

                    g.FillRectangle(brush, rect);
                    g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);

                    DrawInnerText(g, rect);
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
            return new PointF(Width/2,Height/2);
        }
        }
}
