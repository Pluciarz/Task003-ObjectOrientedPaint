using OopPaint.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopPaint.Data.Geometry
{
    internal class Square : FigureToDrawBase, IDescribable, IRightClickable
    {
        public float Side { get; set; }

        public override bool ContainsPoint(PointF p)
        {
            float minX = Location.X;
            float maxX = Location.X + Side;
            float minY = Location.Y;
            float maxY = Location.Y + Side;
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
            return Side * Side;
        }

        public override double GetPerimeter()
        {
            return 4 * Side;
        }
        public override PointF GetCenter()
        {
            return new PointF(Location.X + Side / 2f, Location.Y + Side / 2f);
        }

        string IDescribable.GetDescription()
        {
            return "To jest kwadrat.";
        }

        void IRightClickable.RightClickAction()
        {
            // Zwiększenie rozmiaru kwadratu o 20%
            Side *= 1.2f;
        }

        public override string GetInnerText()
        {
            return $"a = {Side}\nP = {Math.Round(GetPerimeter(), 2)}";
        }
    }
}
