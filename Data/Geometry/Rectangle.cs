using OopPaint.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopPaint.Data.Geometry
{
    internal class Rectangle : FigureToDrawBase, IDescribable, IRightClickable
    {
        public float Width { get; set; }
        public float Height { get; set; }

        public override bool ContainsPoint(PointF p)
        {
            float minX = Location.X;
            float maxX = Location.X + Width;
            float minY = Location.Y;
            float maxY = Location.Y + Height;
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
            return Width * Height;
        }

        public override double GetPerimeter()
        {
            return 2 * (Width + Height);
        }
        public override PointF GetCenter()
        {
            return new PointF(Location.X + Width / 2f, Location.Y + Height / 2f);
        }

        string IDescribable.GetDescription()
        {
            return "To jest prostokąt.";
        }

        void IRightClickable.RightClickAction()
        {
            // Obrócenie prostokąta: zamiena szerokości z wysokością
            (Width, Height) = (Height, Width);
        }

        public override string GetInnerText()
        {
            return $"W = {Width}\nH = {Height}";
        }
    }
}
