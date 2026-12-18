using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace ScoreCenterIconTool
{
    internal static class MakeIcons
    {
        private static Bitmap Draw(bool disabled)
        {
            Bitmap bmp = new Bitmap(100, 100, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Color top = Color.FromArgb(255, 27, 94, 32);
                Color bottom = Color.FromArgb(255, 16, 58, 20);
                if (disabled)
                {
                    top = Color.FromArgb(255, 96, 96, 96);
                    bottom = Color.FromArgb(255, 64, 64, 64);
                }

                using (GraphicsPath path = RoundedRect(new Rectangle(2, 2, 96, 96), 16))
                using (LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(0, 0, 100, 100), top, bottom, 90f))
                {
                    g.FillPath(brush, path);
                }

                Color line = disabled ? Color.FromArgb(255, 210, 210, 210) : Color.FromArgb(255, 255, 255, 255);
                Color patch = disabled ? Color.FromArgb(255, 70, 70, 70) : Color.FromArgb(255, 18, 40, 20);
                Color accent = disabled ? Color.FromArgb(255, 160, 160, 160) : Color.FromArgb(255, 255, 210, 74);

                // Score line at the top
                using (SolidBrush accentBrush = new SolidBrush(accent))
                using (Font scoreFont = new Font("Segoe UI", 20f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    g.DrawString("2:1", scoreFont, accentBrush, new RectangleF(0, 6, 100, 26), format);
                }

                // Ball
                RectangleF ball = new RectangleF(25, 34, 50, 50);
                using (SolidBrush white = new SolidBrush(line))
                {
                    g.FillEllipse(white, ball);
                }
                using (SolidBrush dark = new SolidBrush(patch))
                {
                    using (GraphicsPath centre = RegularPolygon(new PointF(50, 59), 10f, 5, -90f))
                    {
                        g.FillPath(dark, centre);
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        double angle = (-90f + 72f * i) * Math.PI / 180.0;
                        float cx = 50f + (float)Math.Cos(angle) * 20f;
                        float cy = 59f + (float)Math.Sin(angle) * 20f;
                        g.FillEllipse(dark, cx - 4f, cy - 4f, 8f, 8f);
                    }
                }
                using (Pen seam = new Pen(patch, 1.5f))
                {
                    for (int i = 0; i < 5; i++)
                    {
                        double angle = (-90f + 72f * i) * Math.PI / 180.0;
                        PointF from = new PointF(50f + (float)Math.Cos(angle) * 9f, 59f + (float)Math.Sin(angle) * 9f);
                        PointF to = new PointF(50f + (float)Math.Cos(angle) * 18f, 59f + (float)Math.Sin(angle) * 18f);
                        g.DrawLine(seam, from, to);
                    }
                }
            }
            return bmp;
        }

        private static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static GraphicsPath RegularPolygon(PointF centre, float radius, int sides, float startAngle)
        {
            GraphicsPath path = new GraphicsPath();
            PointF[] points = new PointF[sides];
            for (int i = 0; i < sides; i++)
            {
                double angle = (startAngle + 360.0 * i / sides) * Math.PI / 180.0;
                points[i] = new PointF(centre.X + (float)Math.Cos(angle) * radius, centre.Y + (float)Math.Sin(angle) * radius);
            }
            path.AddPolygon(points);
            return path;
        }

        private static int Main(string[] args)
        {
            string folder = args.Length > 0 ? args[0] : ".";
            using (Bitmap normal = Draw(false))
            using (Bitmap disabled = Draw(true))
            {
                normal.Save(Path.Combine(folder, "PluginIcon.png"), ImageFormat.Png);
                disabled.Save(Path.Combine(folder, "PluginIconDisabled.png"), ImageFormat.Png);
            }
            Console.WriteLine("icons written to " + folder);
            return 0;
        }
    }
}
