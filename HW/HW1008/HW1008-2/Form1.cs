using HW1008_2.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HW1008_2
{
    public partial class Form1 : Form
    {
        Image image = Resources.poker;
        Random ran = new Random();
        int[] arr_i;
        int w;
        int h;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            arr_i = Enumerable.Range(0, 52)
                            .OrderBy(x => ran.Next())
                            .Take(5)
                            .ToArray();
            for(int z = 0; z < 5; z++)
            {
                drawPoker(arr_i[z], z);
            }
            
        }
        
        private void drawPoker(int n, int i) //n src i dest
        {

            Rectangle srcRec = new Rectangle(w * (n % 13), h * (n / 13), w, h);
            Rectangle destRec;
            if (i == 2)
            {
                destRec = new Rectangle((w + 5), (h + 5), w, h);
            }
            else { 
                destRec = new Rectangle((w + 5) * (i % 3)*2, (h + 5) * (i / 3)*2, w, h);
            }

            Graphics g = panel1.CreateGraphics();

            g.DrawImage(image, destRec, srcRec, GraphicsUnit.Pixel);
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            w = image.Width / 13;
            h = image.Height / 5;
            arr_i = Enumerable.Range(0, 52)
                            .OrderBy(x => ran.Next())
                            .Take(5)
                            .ToArray();
        }
    }
}
