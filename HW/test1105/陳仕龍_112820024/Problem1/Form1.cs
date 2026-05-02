using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace mid1105
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private Bitmap getNameInText(String name)
        {
            int width = 120*50;
            int height = 50*50;
            Bitmap bmp = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                Font font = new Font("新細明體", 25*20);
                Brush brush = new SolidBrush(Color.FromArgb(0, 0, 0));
                Color targetColor = Color.White;
                g.Clear(Color.White);
                g.DrawString(name, font, brush, 0, 0);

                for (int i = 0; i < bmp.Width; i+=1)
                {
                    for (int ii = 0; ii < bmp.Height; ii+=1)
                    {
                        Rectangle destRec = new Rectangle(0, 0, 3, 3);
                        Rectangle srcRec = new Rectangle(i, ii, 3, 3);
                        if (i%5==0 && ii%5==0 && bmp.GetPixel(i, ii).ToArgb() != targetColor.ToArgb())
                        {
                            bmp.SetPixel(i, ii, Color.FromArgb(255, 0, 0));
                        }
                        else
                        {
                            bmp.SetPixel(i, ii, targetColor);
                        }
                    }
                }
            }
            CreateGraphics().DrawImage(bmp, 0, 0);
            return bmp;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Bitmap bmp = null;
            bmp = getNameInText("仕龍");

        }
    }
}
