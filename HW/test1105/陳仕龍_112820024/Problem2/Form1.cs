using Problem2.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Problem2
{
    public partial class Form1 : Form
    {
        System.Windows.Forms.Timer uiTimer = null;
        Image img = Resources.explosion;
        int counter = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_DoubleClick(object sender, EventArgs e)
        {
            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 100;
            start();
            uiTimer.Tick += uiTimer_Tick;
            
        }
        public void start()
        {
            uiTimer.Start();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void draw_Img(int n)
        {
            int sx = n%5;
            int sy = n/5;
            int width = img.Width/5;
            int height = img.Height/5;
            Rectangle srcRec = new Rectangle(width * sx, height * sy, width, height);
            Rectangle destRec = new Rectangle(MousePosition.X, MousePosition.Y, width, height);

            Graphics g = CreateGraphics();
            g.Clear(BackColor);
            g.DrawImage(img, destRec, srcRec, GraphicsUnit.Pixel);
        }

        private void uiTimer_Tick(object sender, EventArgs e)
        {
            
            
            counter++;
            if (counter <= 23) {
                draw_Img(counter);
            }
            else
            {
                uiTimer.Stop();
                counter = 0;
            }
        }
    }
}
