using OopPaint.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopPaint.Data.Geometry
{
    internal class Circle : FigureToDrawBase, IDescribable, IRightClickable
    {
        public float Radius { get; set; }

        public override bool ContainsPoint(PointF p)
        {
            var center = GetCenter();

            var dx = p.X - center.X;
            var dy = p.Y - center.Y;

            return dx * dx + dy * dy <= Radius * Radius;
        }

        public override void DrawOnCanvas(Graphics g)
        {
            using (var brush = new SolidBrush(FillingColor))
            {
                using (var pen = new Pen(BorderColor, 2))
                {
                    var center = GetCenter();

                    //Wskazówka: klasa powinna zawierać właściwość "Radius"
                    var rect = new RectangleF(center.X - Radius, center.Y - Radius, Radius * 2, Radius * 2);

                    g.FillEllipse(brush, rect);
                    g.DrawEllipse(pen, rect);

                    DrawInnerText(g, rect);
                }
            }
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * Radius;
        }
        public override PointF GetCenter() => Location;

        string IDescribable.GetDescription()
        {
            return "To jest koło.";
        }

        void IRightClickable.RightClickAction()
        {
            // Zamiena kolorów wypełnienia i obramowania
            var tmp = FillingColor;
            FillingColor = BorderColor;
            BorderColor = tmp;

            Radius = Math.Max(5f, Radius + 5f);
        }

        public override string GetInnerText()
        {
            return $"R = {Radius}\nA = {Math.Round(GetArea(), 2)}";
        }
    }
}
