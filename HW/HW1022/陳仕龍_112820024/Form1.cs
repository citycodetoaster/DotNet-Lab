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
using 陳仕龍_112820024.Properties;

namespace 陳仕龍_112820024
{
    public partial class Form1 : Form
    {
        Image image = Resources.poker;
        string value;
        Random ran = new Random();
        int[] arr_i, arr_ii;
        bool[] arr_bool = new bool[20];
        int w;
        int h;
        int[] ints=new int[2];
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            arr_i = Enumerable.Range(0, 52)
                            .OrderBy(x => ran.Next())
                            .Take(10)
                            .ToArray();
            arr_ii = arr_i.Concat(arr_i).ToArray();
            arr_ii = arr_ii.OrderBy(x => ran.Next()).ToArray();
            int.TryParse(value, out int ii);
            for (int i = 0; i < 20; i++)
            {
                drawPokerBack(ii, i);
            }
            for (int i = 0; i < arr_bool.Length; i++)
            {
                arr_bool[i] = false;
            }
        }

        private void drawPoker(int n, int i) //n src i dest
        {

            Rectangle srcRec = new Rectangle(w * (n % 13), h * (n / 13), w, h);
            Rectangle destRec = new Rectangle((w+5) * (i%5), (h+5) * (i/5), w, h);
            Graphics g = board.CreateGraphics();

            g.DrawImage(image, destRec, srcRec, GraphicsUnit.Pixel);
        }

        private void drawPokerBack(int n, int i) //n src i dest
        {
            Rectangle srcRec = new Rectangle(w * n, h * 4, w, h);
            Rectangle destRec = new Rectangle((w + 5) * (i%5), (h + 5) * (i/5), w, h);
            Graphics g = board.CreateGraphics();

            g.DrawImage(image, destRec, srcRec, GraphicsUnit.Pixel);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            value = comboBox1.SelectedItem.ToString();
            int.TryParse(value, out int ii);
            for (int i=0; i<20; i++){
                if (!arr_bool[i]) { 
                drawPokerBack(ii, i);
                }
            }
        }

        private void board_Paint(object sender, PaintEventArgs e)
        {

        }

        private void board_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.X <= (w + 5) * 5 && e.Y <= (h + 5) * 4)
            {
                int z = (e.Y / (h + 5)) * 5 + (e.X / (w + 5)) + 1;
                if (!arr_bool[z - 1])
                {
                    if (ints[0] == 0)
                    {
                        ints[0] = z;
                        arr_bool[z - 1] = true;
                        drawPoker(arr_ii[z - 1], z - 1);
                    }
                    else if (ints[1] == 0)
                    {
                        if (ints[0] != z)
                        {
                            ints[1] = z;
                            arr_bool[z - 1] = true;
                            drawPoker(arr_ii[z - 1], z - 1);
                            Thread.Sleep(300);

                            if (arr_ii[ints[0] - 1] != arr_ii[ints[1] - 1])
                            {
                                arr_bool[ints[0] - 1] = false;
                                arr_bool[ints[1] - 1] = false;
                                int.TryParse(value, out int ii);
                                drawPokerBack(ii, ints[0] - 1);
                                drawPokerBack(ii, ints[1] - 1);
                            }
                            ints[0] = 0;
                            ints[1] = 0;
                        }
                    }
                }

            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            w = image.Width / 13;
            h = image.Height / 5;
            arr_i = Enumerable.Range(0, 52)
                            .OrderBy(x => ran.Next())
                            .Take(10)
                            .ToArray();
            arr_ii = arr_i.Concat(arr_i).ToArray();
            arr_ii = arr_ii.OrderBy(x => ran.Next()).ToArray();
            for (int i = 0; i < arr_bool.Length; i++)
            {
                arr_bool[i]=false;
            }
        }

       
    }
}
