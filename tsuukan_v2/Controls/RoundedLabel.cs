using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tsuukan_v2.Controls
{
    public class RoundedLabel : CtrlLib.MyControls.Label
    {
        private int borderRadius = 10;

        public int BorderRadius
        {
            get { return borderRadius; }
            set
            {
                borderRadius = Math.Max(0, value);
                UpdateRegion();
            }
        }

        public RoundedLabel()
        {
            Resize += (s, e) => UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0)
                return;

            int radius = Math.Min(
                borderRadius,
                Math.Min(Width, Height) / 2
            );

            int diameter = radius * 2;

            using (GraphicsPath path = new GraphicsPath())
            {
                if (radius == 0)
                {
                    path.AddRectangle(
                        new Rectangle(0, 0, Width, Height)
                    );
                }
                else
                {
                    path.AddArc(0, 0, diameter, diameter, 180, 90);
                    path.AddArc(
                        Width - diameter, 0,
                        diameter, diameter, 270, 90
                    );
                    path.AddArc(
                        Width - diameter, Height - diameter,
                        diameter, diameter, 0, 90
                    );
                    path.AddArc(
                        0, Height - diameter,
                        diameter, diameter, 90, 90
                    );

                    path.CloseFigure();
                }

                Region = new Region(path);
            }
        }
    }
}
