using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace HW1008
{
    public partial class Form1 : Form
    {
        Random ran = new Random();
        List<Rectangle> rects = new List<Rectangle>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = panel1.CreateGraphics();
            

            g.Clear(Color.Black);

            for (int i = 0; i < 10; i++)
            {
                
                
                int x = ran.Next(panel1.Width);
                int y = ran.Next(panel1.Height);
                int r = ran.Next(Math.Min(panel1.Width-x, panel1.Height-y));
                Color color = Color.FromArgb(ran.Next(256), ran.Next(256), ran.Next(256));
                Pen pen = new Pen(color, 2);
                g.DrawEllipse(pen, x, y, r, r);
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Graphics g = panel1.CreateGraphics();

            rects.Clear();
            g.Clear(Color.Black);

            for (int i = 0; i < 10; i++)
            {

                
                int x = ran.Next(panel1.Width-20);
                int y = ran.Next(panel1.Height-20);
                int w = ran.Next(20,Math.Min(50, panel1.Width - x));
                int h = ran.Next(20,Math.Min(50, panel1.Height - y));
                Rectangle newRect = new Rectangle(x, y, w, h);
                bool overlap = false;

                foreach (Rectangle r in rects)
                {
                    if (newRect.IntersectsWith(r))
                    {
                        overlap = true;
                        break;
                    }
                }
                if (overlap) {
                    i--;
                    continue;
                }
                Color color = Color.FromArgb(ran.Next(256), ran.Next(256), ran.Next(256));
                Pen pen = new Pen(color, 2);
                g.DrawRectangle(pen, newRect);
                rects.Add(newRect);

            }
        }
    }
}
