using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Crosshair_project
{




    public partial class Form2 : Form
    {

        const int GWL_EXSTYLE = -20;
        const int WS_EX_LAYERED = 0x80000;
        const int WS_EX_TRANSPARENT = 0x20;

        [DllImport("user32.dll", SetLastError = true)]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);


        public bool Is_Overlay_Enabled = true;

        public Form2()
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Get the Graphics object for drawing
            Graphics g = e.Graphics;

            // Define the center of the form
            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;

            int armLength = 5;

            using (Pen crosshairPen = new Pen(Color.White, 2))
            {
                g.DrawLine(crosshairPen, centerX, centerY - armLength, centerX, centerY + armLength);

                g.DrawLine(crosshairPen, centerX - armLength, centerY, centerX + armLength, centerY);
            }
        } 

        private void Form2_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            TransparencyKey = BackColor;

            int style = GetWindowLong(this.Handle, GWL_EXSTYLE);
            SetWindowLong(this.Handle, GWL_EXSTYLE, style | WS_EX_LAYERED | WS_EX_TRANSPARENT);

            timer1.Start();

        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x0084;
            const int HTTRANSPARENT = -1;

            if (m.Msg == WM_NCHITTEST)
            {

                m.Result = (IntPtr)HTTRANSPARENT;
                return;
            }
            base.WndProc(ref m);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            bool Is_Right_Click_Held = (GetAsyncKeyState(0x02) & 0x8000) != 0;
            bool Is_Delete_Pressed = (GetAsyncKeyState(0x2E) & 0x8000) != 0;

            if (Is_Delete_Pressed)
            {
                states.Is_Overlay_Visible = false;
                this.Close();
                Form1 form1 = new Form1();
                form1.Show();

                return;
            }

            {
                if (Is_Right_Click_Held && states.Is_RightClick_Enabled)
                {
                    this.Hide();
                }
                else
                {
                    this.Show();
                    this.TopMost = true;
                }
            }
        }

    }
}
