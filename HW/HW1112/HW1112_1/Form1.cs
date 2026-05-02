using HW1112_1.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HW1112_1
{
    public partial class Form1 : Form
    {
        Random rand = new Random();
        Image image = Resources.poker;
        Timer timer = new Timer();
        int card_width, card_height;

        struct vector
        {
            public int x, y;
        }
        struct card
        {
            public int n;
            public vector local;
            public vector move;
        }
        List<card> cards = new List<card>();
        List<card> cards2 = new List<card>();
        public Form1()
        {
            InitializeComponent();
            card_width = image.Width/13;
            card_height = image.Height/5;
            this.WindowState = FormWindowState.Maximized;
            panel1.Dock = DockStyle.Fill;
            timer.Interval = 50; // 大約 60 FPS（1000/60≈16）
            timer.Tick += (s, e) => DrawBMP();
        }

        void load_card()
        {
            cards = Enumerable.Range(0, 52)
                           .Select(i => new card
                           {
                               n=i
                           }
                            )
                           .OrderBy(x => rand.Next())
                           .Take(26)
                           .ToList();
            cards2 = cards.Concat(cards)
                          .Select(c => new card
                                {
                                    n= c.n,
                                    local = new vector { x = rand.Next(panel1.Width - card_width), y = rand.Next(panel1.Height - card_height) },
                                    move = new vector {x = rand.Next(30) - 15,y = rand.Next(30) - 15}
                                })
                          .OrderBy(x => rand.Next())
                          .ToList();
        }

        void DrawBMP()
        {
            Graphics p = panel1.CreateGraphics();
            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);
            Graphics b = Graphics.FromImage(bmp);
            b.Clear(panel1.BackColor);
            for (int i = 0; i <cards2.Count; i++)
            {
                int card_n = cards2[i].n;
                Rectangle srcRec = new Rectangle(card_width * (card_n % 13), card_height * (card_n / 13), card_width, card_height);
                var c = cards2[i];
                c.local.x += c.move.x;
                c.local.y += c.move.y;
                if(c.local.x<0|| c.local.x > panel1.Width)
                {
                    c.move.x *= -1;
                }
                if (c.local.y < 0 || c.local.y > panel1.Height)
                {
                    c.move.y *= -1;
                }
                cards2[i] = c;
                Rectangle destRec = new Rectangle(c.local.x, c.local.y, card_width, card_height);
                b.DrawImage(image,destRec, srcRec, GraphicsUnit.Pixel);
                
            }
            p.DrawImage(bmp, 0, 0);
        }



        private void button1_Click(object sender, EventArgs e)
        {
            load_card();
            timer.Start();

        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            for (int i = cards2.Count-1; i >0 ; i--)
            {
                card c = new card { n=cards2[i].n, local = cards2[i].local, move = cards2[i].move };
                if(e.X>=c.local.x && 
                    e.X<=c.local.x+card_width &&
                    e.Y >= c.local.y &&
                    e.Y <= c.local.y + card_height
                    )
                {
                    cards2.RemoveAt(i);
                    cards2.Add(c);
                    break;
                }
                
            }
            if (cards2[cards2.Count - 1].n == cards2[cards2.Count - 2].n)
            {
                cards2.RemoveAt(cards2.Count - 1);
                cards2.RemoveAt(cards2.Count - 1);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            panel1.Width = this.ClientSize.Width;
            panel1.Height = this.ClientSize.Height - 50; // 想扣多少自己改
        }

    }
}
