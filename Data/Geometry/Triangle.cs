using OopPaint.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopPaint.Data.Geometry
{
    internal class Triangle : FigureToDrawBase, IDescribable, IRightClickable
    {
        private static readonly Random _rnd = new Random();

        public override bool ContainsPoint(PointF p)
        {
            float area = TriangleArea(_p1, _p2, _p3);
            float a1 = TriangleArea(p, _p2, _p3);
            float a2 = TriangleArea(_p1, p, _p3);
            float a3 = TriangleArea(_p1, _p2, p);

            return Math.Abs(area - (a1 + a2 + a3)) <= 0.5f;
        }

        private float TriangleArea(PointF p1, PointF p2, PointF p3)
        {
            // Poprawna formuła pola trójkąta (determinant / 2)
            return Math.Abs((p1.X * (p2.Y - p3.Y) + p2.X * (p3.Y - p1.Y) + p3.X * (p1.Y - p2.Y)) / 2f);
        }

        private PointF _p1 => Location;
        private PointF _p2 => new(Location.X + BaseWidth, Location.Y);
        private PointF _p3 => new(Location.X, Location.Y + Height);

        public float BaseWidth { get; set; }
        public float Height { get; set; }

        public override void DrawOnCanvas(Graphics g)
        {
            using (var brush = new SolidBrush(FillingColor))
            {
                using (var pen = new Pen(BorderColor, 2))
                {
                    var points = new[] { _p1, _p2, _p3 };
                    g.FillPolygon(brush, points);
                    g.DrawPolygon(pen, points);

                    var bounds = RectangleF.FromLTRB(
                        Math.Min(Math.Min(_p1.X, _p2.X), _p3.X),
                        Math.Min(Math.Min(_p1.Y, _p2.Y), _p3.Y),
                        Math.Max(Math.Max(_p1.X, _p2.X), _p3.X),
                        Math.Max(Math.Max(_p1.Y, _p2.Y), _p3.Y));

                    DrawInnerText(g, bounds);
                }
            }
        }

        public override double GetArea()
        {
            return BaseWidth * Height / 2;
        }

        public override double GetPerimeter()
        {
            return Math.Sqrt(BaseWidth * BaseWidth + Height * Height) + BaseWidth + Height;
        }
        public override PointF GetCenter()
        {
            return new PointF((_p1.X + _p2.X + _p3.X) / 3f, (_p1.Y + _p2.Y + _p3.Y) / 3f);
        }

        string IDescribable.GetDescription()
        {
            return "To jest trójkąt.";
        }

        void IRightClickable.RightClickAction()
        {
            // Zmienianie losowo rozmiarów trójkąta (~±20%) i przy okazji losowanie koloru wypełnienia
            var factorBase = 0.8f + (float)_rnd.NextDouble() * 0.4f; // [0.8,1.2]
            var factorHeight = 0.8f + (float)_rnd.NextDouble() * 0.4f;

            BaseWidth = Math.Max(5f, BaseWidth * factorBase);
            Height = Math.Max(5f, Height * factorHeight);

            // Losowy kolor wypełnienia
            FillingColor = Color.FromArgb(255, _rnd.Next(30, 226), _rnd.Next(30, 226), _rnd.Next(30, 226));
        }

        public override string GetInnerText()
        {
            return $"A = {Math.Round(GetArea(), 2)}\nO = {Math.Round(GetPerimeter(), 2)}";
        }
    }
}
