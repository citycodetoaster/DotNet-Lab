using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1015_2
{
    public partial class Form1 : Form
    {
        private int n = 10;
        Random ran = new Random();
        Rectangle[] recs;
        Color[] colors;

        class Rectangle
        {
            public int Width, Height;
            public float X,Y;
            public vec Vec = new vec();
        }
        struct vec {
            public int x, y;
        }
        public Form1()
        {
            InitializeComponent();
            recs = new Rectangle[n];
            colors = new Color[n];
            for (int i = 0; i < n; i++) {
                colors[i] = Color.FromArgb(ran.Next(256),ran.Next(256),ran.Next(256));
                recs[i] = new Rectangle();
                recs[i].Width = ran.Next(30,60);
                recs[i].Height = ran.Next(30, 60);
                recs[i].X = ran.Next(panel1.Width - recs[i].Width);
                recs[i].Y = ran.Next(panel1.Height - recs[i].Height);
                recs[i].Vec.x = ran.Next(5, 30);
                recs[i].Vec.y = ran.Next(5, 30);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g2 = panel1.CreateGraphics();
            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);
            Graphics g = Graphics.FromImage(bmp);
            for (int q = 0; q < 1000; q++) {
                
                g.Clear(BackColor);

                for (int i = 0; i < n; i++)
                {
                    Pen p = new Pen(colors[i]);
                    g.DrawRectangle(p, recs[i].X, recs[i].Y, recs[i].Width, recs[i].Height);
                    recs[i].X += recs[i].Vec.x * (float)0.05;
                    recs[i].Y += recs[i].Vec.y * (float)0.05;
                    if (recs[i].X + recs[i].Width >= panel1.Width || recs[i].X <= 0)
                    {
                        recs[i].Vec.x = -1 * recs[i].Vec.x;
                    }
                    if (recs[i].Y + recs[i].Height >= panel1.Height || recs[i].Y <= 0)
                    {
                        recs[i].Vec.y = -1 * recs[i].Vec.y;
                    }

                }
                g2.DrawImage(bmp, 0, 0);
            }
            
            
        }
    }
}
