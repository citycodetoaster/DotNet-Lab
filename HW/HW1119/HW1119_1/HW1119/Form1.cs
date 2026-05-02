using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HW1119
{
    public partial class Form1 : Form
    {
        int[,] minemap = new int[10,10];
        int blocksize = 30;
        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(450, 450);
            panel1.Size = new Size(305, 305);
            button1.Location = new Point(350, 0);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < minemap.GetLength(0); i++)
            {
                for (int ii = 0; ii < minemap.GetLength(1); ii++)
                {
                    minemap[i, ii] = 0;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < minemap.GetLength(0); i++)
            {
                for(int ii = 0; ii < minemap.GetLength(1); ii++)
                {
                    minemap[i,ii] = 0;
                }
            }
            DrawBMP();
        }

        void DrawBMP()
        {
            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);
            Graphics g = Graphics.FromImage(bmp);
            Pen pen = new Pen(Color.Red);
            g.Clear(panel1.BackColor);
            for (int i = 0; i < minemap.GetLength(0); i++)
            {
                for (int ii = 0; ii < minemap.GetLength(1); ii++)
                {
                    g.DrawRectangle(pen, blocksize * i, blocksize * ii, blocksize, blocksize);
                    if (minemap[i, ii] > 9) { minemap[i, ii] = 9; }
                    string t = minemap[i, ii].ToString();
                    SizeF size = g.MeasureString(t, new Font("新細明體", 16));
                    if (minemap[i, ii] == 9) {
                        g.DrawString(t, new Font("新細明體", 16), Brushes.Red, blocksize * i + (blocksize - size.Width) / 2, blocksize * ii + (blocksize - size.Height) / 2);
                    }
                    else if (minemap[i, ii] == 0)
                    {
                        g.DrawString(t, new Font("新細明體", 16), Brushes.Black, blocksize * i + (blocksize - size.Width) / 2, blocksize * ii + (blocksize - size.Height) / 2);
                    }
                    else
                    {
                        g.DrawString(t, new Font("新細明體", 16), Brushes.Blue, blocksize * i + (blocksize - size.Width) / 2, blocksize * ii + (blocksize - size.Height) / 2);
                    }

                }
            }
            Graphics g2 = panel1.CreateGraphics();
            
            g2.DrawImage(bmp, 0, 0);
        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                int newX = e.Location.X / blocksize;
                int newY = e.Location.Y / blocksize;
                if (newX < 0 || newX > 9 || newY < 0 || newY > 9)
                {
                    return;
                }
                if(minemap[newX, newY] != 9)
                {
                    minemap[newX, newY] = 9;
                    if(newX==0 && newY == 0)
                    {
                        minemap[newX    , newY + 1]++;
                        minemap[newX + 1, newY    ]++;
                        minemap[newX + 1, newY + 1]++;
                    }
                    else if (newX == 9 && newY == 0)
                    {
                        minemap[newX    , newY + 1]++;
                        minemap[newX - 1, newY    ]++;
                        minemap[newX - 1, newY + 1]++;
                    }
                    else if (newX == 0 && newY == 9)
                    {
                        minemap[newX    , newY - 1]++;
                        minemap[newX + 1, newY    ]++;
                        minemap[newX + 1, newY - 1]++;
                    }
                    else if (newX == 9 && newY == 9)
                    {
                        minemap[newX    , newY - 1]++;
                        minemap[newX - 1, newY    ]++;
                        minemap[newX - 1, newY - 1]++;
                    }
                    else if (newX == 0)
                    {
                        minemap[newX    , newY - 1]++;
                        minemap[newX    , newY    ]++;
                        minemap[newX    , newY + 1]++;
                        minemap[newX + 1, newY - 1]++;
                        minemap[newX + 1, newY    ]++;
                        minemap[newX + 1, newY + 1]++;
                    }
                    else if (newX == 9)
                    {
                        minemap[newX    , newY - 1]++;
                        minemap[newX    , newY    ]++;
                        minemap[newX    , newY + 1]++;
                        minemap[newX - 1, newY - 1]++;
                        minemap[newX - 1, newY    ]++;
                        minemap[newX - 1, newY + 1]++;
                    }
                    else if (newY == 0)
                    {
                        minemap[newX - 1, newY    ]++;
                        minemap[newX    , newY    ]++;
                        minemap[newX + 1, newY    ]++;
                        minemap[newX - 1, newY + 1]++;
                        minemap[newX    , newY + 1]++;
                        minemap[newX + 1, newY + 1]++;
                    }
                    else if (newY == 9)
                    {
                        minemap[newX - 1, newY    ]++;
                        minemap[newX    , newY    ]++;
                        minemap[newX + 1, newY    ]++;
                        minemap[newX - 1, newY - 1]++;
                        minemap[newX    , newY - 1]++;
                        minemap[newX + 1, newY - 1]++;
                    }
                    else
                    {
                        minemap[newX - 1, newY - 1]++;
                        minemap[newX - 1, newY    ]++;
                        minemap[newX - 1, newY + 1]++;
                        minemap[newX    , newY - 1]++;
                      //minemap[newX    , newY    ]++;
                        minemap[newX    , newY + 1]++;
                        minemap[newX + 1, newY - 1]++;
                        minemap[newX + 1, newY    ]++;
                        minemap[newX + 1, newY + 1]++;
                    }

                    DrawBMP();
                }
            }
        }
    }
}
