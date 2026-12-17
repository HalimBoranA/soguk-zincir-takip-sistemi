using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SogukZincirUygulama
{
    public static class Tema
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr pencere, int ozellik, ref int deger, int boyut);

        public static void Uygula(Form form)
        {
            form.HandleCreated += (s, e) =>
            {
                int acik = 1;
                DwmSetWindowAttribute(form.Handle, 20, ref acik, 4);
            };

            foreach (Control parca in form.Controls)
            {
                if (parca is Button || (parca is Panel && parca.Name != "pnl_Icerik"))
                {
                    Yuvarla(parca);
                    parca.SizeChanged += (s, e) => Yuvarla((Control)s);
                }
            }
        }

        private static void Yuvarla(Control parca)
        {
            int cap = 16;
            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(0, 0, cap, cap, 180, 90);
            yol.AddArc(parca.Width - cap, 0, cap, cap, 270, 90);
            yol.AddArc(parca.Width - cap, parca.Height - cap, cap, cap, 0, 90);
            yol.AddArc(0, parca.Height - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            parca.Region = new Region(yol);
        }
    }
}
