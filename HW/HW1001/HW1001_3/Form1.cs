using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HW1001_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = CreateGraphics();
            Pen sinpen = new Pen(Color.Red, 2);
            Pen cospen = new Pen(Color.Yellow, 2);
            Pen pen = new Pen(Color.Cyan, 2);
            g.Clear(Color.Black);

            float maxX = 2 * (float)Math.PI;
            float step = (float)0.1;

            int startX = 0;
            int startY = 200;

            int scale = 80;

            float preX=0, presinY=200, precosY=100;

            for(float x = 0; x <maxX; x += step)
            {
                g.DrawLine(pen, preX *scale , startY, x *scale, startY);

                g.DrawLine(sinpen, preX*scale, presinY, x*scale, startY - (float)(Math.Sin(x) * 100));

                g.DrawLine(cospen, preX*scale, precosY, x*scale, startY-(float)(Math.Cos(x) * 100));

                preX = x;
                precosY = startY - (float)(Math.Cos(x)*100);
                presinY = startY - (float)(Math.Sin(x)*100);

            }
        }
    }
}
