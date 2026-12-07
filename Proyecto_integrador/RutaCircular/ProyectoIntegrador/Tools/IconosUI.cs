using System.Drawing;
using System.Drawing.Drawing2D;

namespace RutaCircular.Tools
{
    
    public static class IconosUI
    {
        public enum Icono { Mapa, Dashboard, Puntos, Salir }

        private static readonly Color GrisClaro = Color.FromArgb(205, 205, 210);
        private static readonly Color GrisOscuro = Color.FromArgb(105, 105, 114);

        public static Bitmap Crear(Icono icono, int size = 36)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.ScaleTransform(size / 44f, size / 44f);

            using var relleno = new LinearGradientBrush(new Rectangle(0, 0, 44, 44), GrisClaro, GrisOscuro, 90f);

            switch (icono)
            {
                case Icono.Mapa:
                    
                    g.FillEllipse(relleno, 10, 4, 24, 24);
                    g.FillPolygon(relleno, new[] { new PointF(12.5f, 22f), new PointF(31.5f, 22f), new PointF(22f, 41f) });
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.FillEllipse(Brushes.Transparent, 17.5f, 11.5f, 9, 9);
                    break;

                case Icono.Dashboard:
                    
                    g.FillRectangle(relleno, 5, 24, 9, 16);
                    g.FillRectangle(relleno, 17.5f, 14, 9, 26);
                    g.FillRectangle(relleno, 30, 4, 9, 36);
                    break;

                case Icono.Puntos:
                    
                    g.FillRectangle(relleno, 17, 3, 10, 4);
                    g.FillRectangle(relleno, 6, 8, 32, 5);
                    g.FillPolygon(relleno, new[] { new PointF(9, 15), new PointF(35, 15), new PointF(32, 41), new PointF(12, 41) });
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.FillRectangle(Brushes.Transparent, 16.5f, 20, 2.5f, 16);
                    g.FillRectangle(Brushes.Transparent, 25, 20, 2.5f, 16);
                    break;

                case Icono.Salir:
                    
                    using (var path = RectRedondeado(4, 4, 30, 36, 5))
                        g.FillPath(relleno, path);
                    using (var claro = new SolidBrush(Color.FromArgb(235, 235, 240)))
                    {
                        g.FillRectangle(claro, 13, 19, 15, 6);
                        g.FillPolygon(claro, new[] { new PointF(26, 12), new PointF(41, 22), new PointF(26, 32) });
                    }
                    break;
            }

            return bmp;
        }

        
        public static Bitmap Avatar(int size = 60)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var circulo = new GraphicsPath();
            circulo.AddEllipse(0, 0, size - 1, size - 1);
            g.SetClip(circulo);

            using (var fondo = new LinearGradientBrush(new Rectangle(0, 0, size, size), Color.FromArgb(215, 215, 220), Color.FromArgb(150, 150, 158), 90f))
                g.FillPath(fondo, circulo);

            using var figura = new SolidBrush(Color.FromArgb(105, 105, 114));
            float r = size * 0.17f;
            g.FillEllipse(figura, size / 2f - r, size * 0.20f, r * 2, r * 2);
            g.FillEllipse(figura, size * 0.20f, size * 0.60f, size * 0.60f, size * 0.60f);

            return bmp;
        }

        
        public static Bitmap Logo(int size = 56)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var verdeClaro = Color.FromArgb(110, 231, 183);
            var verde = Color.FromArgb(52, 211, 153);
            var verdeOscuro = Color.FromArgb(16, 150, 110);

            
            float m = size * 0.09f;
            var rect = new RectangleF(m, m, size - 2 * m, size - 2 * m);
            using (var grad = new LinearGradientBrush(new Rectangle(0, 0, size, size), verdeClaro, verdeOscuro, 45f))
            using (var pen = new Pen(grad, size * 0.09f)
            {
                StartCap = LineCap.Round,
                CustomEndCap = new AdjustableArrowCap(3.0f, 3.0f)
            })
            {
                g.DrawArc(pen, rect, 205, 130);
                g.DrawArc(pen, rect, 25, 130);
            }

            
            float pw = size * 0.30f;         
            float cx = size / 2f;
            float top = size * 0.26f;
            using (var blanco = new SolidBrush(Color.FromArgb(245, 247, 250)))
            {
                g.FillEllipse(blanco, cx - pw / 2f, top, pw, pw);
                g.FillPolygon(blanco, new[]
                {
                    new PointF(cx - pw * 0.42f, top + pw * 0.78f),
                    new PointF(cx + pw * 0.42f, top + pw * 0.78f),
                    new PointF(cx, top + pw * 1.55f)
                });
            }
            using (var hueco = new SolidBrush(verde))
            {
                float h = pw * 0.36f;
                g.FillEllipse(hueco, cx - h / 2f, top + pw / 2f - h / 2f, h, h);
            }

            return bmp;
        }

        private static GraphicsPath RectRedondeado(float x, float y, float w, float h, float r)
        {
            var p = new GraphicsPath();
            float d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
