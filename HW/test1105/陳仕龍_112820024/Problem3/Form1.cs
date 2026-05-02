using Problem3.Properties;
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

namespace Problem3
{
    public partial class Form1 : Form
    {


        bool[,] map_pocker =
        {
            { true,!true,!true,!true, true, true, true, true, true, true, true, true, true, true, true, true,!true,!true,!true, true, },
            { true,!true,!true,!true,!true,!true,!true,!true,!true, true, true,!true,!true,!true,!true, true,!true,!true,!true, true, },
            { true,!true,!true,!true,!true,!true,!true,!true,!true, true, true,!true,!true,!true,!true, true,!true,!true,!true, true, },
            { true, true, true, true,!true,!true,!true,!true,!true, true, true,!true,!true,!true,!true, true, true, true, true, true, },
            { true, true, true, true,!true,!true,!true,!true,!true, true, true,!true,!true,!true,!true,!true,!true,!true, true, true, },
            { true, true, true, true,!true,!true,!true,!true,!true, true, true, true, true, true, true,!true,!true,!true, true, true, },
            { true, true, true, true, true, true, true, true, true, true, true, true, true, true, true,!true,!true,!true, true, true, },
            { true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, }
        };
        Random ran = new Random();
        int[] arr_i, arr_ii;
        int w;
        int h;
        int[] ints = new int[2];
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            w = Resources.poker.Width / 13;
            h = Resources.poker.Height / 5;
            arr_i = Enumerable.Range(0, 52)
                            .OrderBy(x => ran.Next())
                            .Take(92 / 2)
                            .ToArray();
            arr_ii = arr_i.Concat(arr_i).ToArray();
            arr_ii = arr_ii.OrderBy(x => ran.Next()).ToArray();
            panel1.Width = (w+5)*20;
            panel1.Height = (h+5)*8;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = panel1.CreateGraphics();
            int count = 0;
            for (int i = 0; i < 20; i++)
            {
                for(int j = 0; j < 8; j++)
                {
                    
                    if (map_pocker[j, i])
                    {
                        if (MousePosition.X >= i * (w + 5) && MousePosition.X <= (i + 1) * (w + 5))
                        {
                            if (MousePosition.Y >= j * (w + 5) && MousePosition.Y <= (j + 1) * (w + 5))
                            {
                                if (ints[0] != 0)
                                {

                                }
                            }
                        }
                        drawPoker(i, j, count);
                        count++;
                    }
                }
            }
        }

        private void drawPoker(int i, int j, int count) //n src i dest
        {
            int n = arr_ii[count];
            Rectangle srcRec = new Rectangle(w * (n % 13), h * (n / 13), w, h);
            Rectangle destRec = new Rectangle((w + 5) * i, (h + 5) * j, w, h);
            Graphics g = panel1.CreateGraphics();

            g.DrawImage(Resources.poker, destRec, srcRec, GraphicsUnit.Pixel);
        }

    }
}
