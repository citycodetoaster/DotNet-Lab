using HW1112_3.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HW1112_3
{
    public partial class Form1 : Form
    {
        int[] mine;
        int[,] mine_map;
        Random ran = new Random();
        Image[] image;
        public Form1()
        {
            InitializeComponent();
            image = new Image[]
                {
                    Resources.question,
                    Resources.open1,
                    Resources.open2,
                    Resources.open3,
                    Resources.open4,
                    Resources.open5,
                    Resources.open6,
                    Resources.open7,
                    Resources.open8,
                    Resources.mine_ceil,
                };  
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mine_map = new int[20, 16];
            new_mine();
            new_map();
            draw_map();
        }

        void draw_map()
        {
            Graphics p = panel1.CreateGraphics();
            p.Clear(panel1.BackColor);
            for (int i = 0; i < mine_map.GetLength(0); i++) {
                for (int ii = 0; ii < mine_map.GetLength(1); ii++)
                {
                    int id = mine_map[i, ii];
                    p.DrawImage(image[id], i* image[id].Width, ii * image[id].Height, image[id].Width, image[id].Height);         
                }
            }
        }

        void new_mine()
        {
            mine = new int[20];
            mine = Enumerable.Range(0, 16 * 20)
                            .OrderBy(i => ran.Next())
                            .Take(20)
                            .ToArray();
        }

        void num_add(int X, int Y)
        {
            if (X < 0 || Y < 0 || X >= 20 || Y >= 16)
            {
                return;
            }
            else
            {
                mine_map[X, Y]++;
                if (mine_map[X, Y] > 9) { mine_map[X, Y] = 9; }
            }
        }

        void new_map()
        {
            for (int i = 0; i < mine.Length; i++)
            {
                num_add(mine[i] % 20 - 1, mine[i] / 20 - 1);
                num_add(mine[i] % 20 - 1, mine[i] / 20);
                num_add(mine[i] % 20 - 1, mine[i] / 20 + 1);
                
                num_add(mine[i] % 20 - 0, mine[i] / 20 - 1);
                mine_map[mine[i] % 20, mine[i] / 20] = 9;
                num_add(mine[i] % 20 - 0, mine[i] / 20 + 1);
                
                num_add(mine[i] % 20 + 1, mine[i] / 20 - 1);
                num_add(mine[i] % 20 + 1, mine[i] / 20);
                num_add(mine[i] % 20 + 1, mine[i] / 20 + 1);
            }
        }
    }
}
