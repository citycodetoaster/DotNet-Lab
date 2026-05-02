//=== 貼上程式碼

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
        //List<int> cards2 = new List<int>();
        public Form1()
        {
            InitializeComponent();
            card_width = image.Width/13;
            card_height = image.Height/5;
            this.WindowState = FormWindowState.Maximized;
            panel1.Dock = DockStyle.Fill;
            timer.Interval = 33; // 大約 60 FPS（1000/60≈16）
            timer.Tick += (s, e) => DrawBMP();
        }

        void load_card()
        {
            cards = Enumerable.Range(0, 52)
                           .Select(i => new card
                           {
                               n=i,
                               local = new vector { x=rand.Next(panel1.Width-card_width), y=rand.Next(panel1.Height-card_height)},
                               move = new vector { x=rand.Next(100)-50, y=rand.Next(100)-50}
                           }
                            )
                           .OrderBy(x => rand.Next())
                           .Take(52)
                           .ToList();
            //cards2 = card.Concat(card).ToList();
            //cards2 = card2.OrderBy(x => rand.Next()).ToList();
        }

        void DrawBMP()
        {
            Graphics p = panel1.CreateGraphics();
            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);
            Graphics b = Graphics.FromImage(bmp);
            b.Clear(panel1.BackColor);
            for (int i = 0; i <cards.Count; i++)
            {
                Rectangle srcRec = new Rectangle(card_width * (i % 13), card_height * (i / 13), card_width, card_height);
                var c = cards[i];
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
                cards[i] = c;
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            panel1.Width = this.ClientSize.Width;
            panel1.Height = this.ClientSize.Height - 50; 
        }

    }
}
