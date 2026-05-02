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

namespace HW1015
{
    public partial class Form1 : Form
    {
        Random ran = new Random();
        int[] arr_i = new int[15];
        int[,] arr_ii = new int[10,10];
        public Form1()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            mine_put();
            text_count();
            draw_map();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            mine_put();
            text_count();
            draw_map();
        }
        private void text_count()
        {
            label1.Text = string.Empty;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (arr_ii[i, j] > 9)
                    {
                        label1.Text += "9 ";
                    }
                    else
                    {
                        label1.Text += arr_ii[i, j].ToString() + " ";
                    }
                }
                label1.Text += "\n";
            }
        }

        private void mine_put()
        {
            arr_i = Enumerable.Range(0, 100)
                            .OrderBy(x => ran.Next())
                            .Take(15)
                            .ToArray();
            arr_ii = new int[10, 10];
            for (int i = 0; i < arr_i.Length; i++)
            {
                int y = arr_i[i] / 10, x = arr_i[i] % 10;
                arr_ii[x, y] = 9;

                if (x == 0)
                {
                    arr_ii[x + 1, y]++;
                    if (y != 9)
                    {
                        arr_ii[x, y + 1]++;
                        arr_ii[x + 1, y + 1]++;
                    }
                    if (y != 0)
                    {
                        arr_ii[x, y - 1]++;
                        arr_ii[x + 1, y - 1]++;
                    }
                }
                else if (x == 9)
                {
                    arr_ii[x - 1, y]++;
                    if (y != 9)
                    {
                        arr_ii[x, y + 1]++;
                        arr_ii[x - 1, y + 1]++;
                    }
                    if (y != 0)
                    {
                        arr_ii[x, y - 1]++;
                        arr_ii[x - 1, y - 1]++;
                    }
                }
                else
                {
                    arr_ii[x + 1, y]++;
                    arr_ii[x - 1, y]++;
                    if (y != 9)
                    {
                        arr_ii[x, y + 1]++;
                        arr_ii[x - 1, y + 1]++;
                        arr_ii[x + 1, y + 1]++;
                    }
                    if (y != 0)
                    {
                        arr_ii[x, y - 1]++;
                        arr_ii[x - 1, y - 1]++;
                        arr_ii[x + 1, y - 1]++;
                    }
                }
            }
        }
        private void draw_map()
        {
            int size = 25;
            Graphics g = panel1.CreateGraphics();
            Pen p = new Pen(Color.Red);
            g.Clear(Color.White);
            Font font = new Font("新細明體", 16);
            for (int i = 0; i < 10; i++)
            {
                for (int ii = 0; ii < 10; ii++)
                {
                    g.DrawRectangle(p, i * size, ii * size, size, size);
                    
                    string t = (arr_ii[ii, i]>9? "9": arr_ii[ii,i].ToString());
                    SizeF sizeT = g.MeasureString(t, font);
                    g.DrawString(t, font, Brushes.Blue, i*size + (size - sizeT.Width)/2, ii*size + (size - sizeT.Height) / 2);
                }
            }
        }
    }
}
