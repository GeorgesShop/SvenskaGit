using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Svenska
{
    /// <summary>
    /// Font autoscaling can leave the window smaller than its controls.
    /// Size the client to those controls so the form opens showing the whole layout.
    /// </summary>
    internal static class FormLayout
    {
        public static void FitClientToControls (Form form)
        {
            if (form == null) return;

            int right = 0;
            int bottom = 0;
            foreach (Control c in form.Controls)
            {
                if (c == null || c.Dock != DockStyle.None) continue;
                if (c.Name == "labelCorner") continue;
                if (c.Right > right) right = c.Right;
                if (c.Bottom > bottom) bottom = c.Bottom;
            }

            const int pad = 16;
            int width = right + pad;
            int height = bottom + pad;
            if (width < 200) width = form.ClientSize.Width;
            if (height < 150) height = form.ClientSize.Height;

            Rectangle work = Screen.FromControl(form).WorkingArea;
            int chromeW = Math.Max(0, form.Width - form.ClientSize.Width);
            int chromeH = Math.Max(0, form.Height - form.ClientSize.Height);
            int maxW = Math.Max(200, work.Width - chromeW);
            int maxH = Math.Max(150, work.Height - chromeH);
            form.AutoScroll = width > maxW || height > maxH;
            if (width > maxW) width = maxW;
            if (height > maxH) height = maxH;

            form.ClientSize = new Size(width, height);
            int x = work.Left + Math.Max(0, (work.Width - form.Width) / 2);
            int y = work.Top + Math.Max(0, (work.Height - form.Height) / 2);
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(x, y);
        }
    }

    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main ()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SvenskaForm1());
        }
    }
}
