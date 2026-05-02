using PuzzleGame.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PuzzleGame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }
        int row, col;
        public PuzzlePiece[] createPuzzles(Image image, int row2, int col2)
        {
            row = row2;
            col = col2;
            int pieceW = image.Width / col;
            int pieceH = image.Height / row;
            PuzzlePiece[] puzzles = new PuzzlePiece[row * col];
            Bitmap piece;
            int index = 0;

            for (int r = 0; r < row; r++)
            {
                for (int c = 0; c < col; c++)
                {
                    puzzles[index] = new PuzzlePiece();
                    piece = new Bitmap(pieceW, pieceH);
                    Graphics g = Graphics.FromImage(piece);

                    g.DrawImage(image,
                        new Rectangle(0, 0, pieceW, pieceH),
                        new Rectangle(c * pieceW, r * pieceH, pieceW, pieceH),
                        GraphicsUnit.Pixel);

                    puzzles[index].Image = piece;
                    puzzles[index].realX = c * pieceW + panel1.Location.X;
                    puzzles[index].realY = r * pieceH + panel1.Location.Y;
                    puzzles[index].Width = pieceW;
                    puzzles[index].Height = pieceH;
                    puzzles[index].tag = index;
                    puzzles[index].Left = c * (pieceW+10)+24 + image.Width;
                    puzzles[index].Top = r * (pieceH+10) +40;

                    index++;
                }
            }
            return puzzles;
        }

        private void draw_rec(int x, int y)
        {
            Image img = Resources.sample;
            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);
            Graphics g = Graphics.FromImage(bmp);
            Graphics g2 = panel1.CreateGraphics();
            g.Clear(BackColor);
            Pen p = new Pen(Color.Red);
            for (int i = 0; i < y; i++)
            {
                for(int ii = 0; ii< x; ii++)
                {
                    g.DrawRectangle(p, (img.Width/y)*i, (img.Height/x)*ii, img.Width/y, img.Height/x);
                }
            }
            g2.DrawImage(bmp, 0, 0);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Image img = Resources.sample; // 你想切的圖
            var pieces = createPuzzles(img, 3, 3);   // 3x3 拼圖
            foreach (var p in pieces)
            {
                this.Controls.Add(p); // 加到表單上
            }
            panel1.Width = img.Width+10;
            panel1.Height = img.Height+10;
            draw_rec(3, 3);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            release_pizzle();
            Image img = Resources.sample; // 你想切的圖
            var pieces = createPuzzles(img, 3, 3);   // 3x3 拼圖
            foreach (var p in pieces)
            {
                this.Controls.Add(p); // 加到表單上
            }
            draw_rec(3, 3);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            release_pizzle();
            Image img = Resources.sample; // 你想切的圖
            var pieces = createPuzzles(img, 4, 5);   // 4x5 拼圖
            foreach (var p in pieces)
            {
                this.Controls.Add(p); // 加到表單上
            }
            draw_rec(4, 5);
        }

        private void release_pizzle()
        {
            foreach (Control c in this.Controls.OfType<PuzzlePiece>().ToList())
            {
                this.Controls.Remove(c);
                c.Dispose(); // 釋放資源
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            draw_rec(row, col);
            
        }
    }

    public class PuzzlePiece : PictureBox
    {
        public static int released = -1;  // 記錄當前釋放的拼圖編號
        public bool dragging = false;     // 是否正在拖曳
        int prevX, prevY;
        public int tag = -1;              // 拼圖編號
        public int realX, realY;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (tag >= 0)
            {
                dragging = true;
                prevX = e.X;
                prevY = e.Y;

                // 把這個拼圖提升到最上層
                this.Parent.Controls.SetChildIndex(this, 0);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging)
            {
                int dx = e.X - prevX;
                int dy = e.Y - prevY;
                Left += dx;
                Top += dy;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            dragging = false;
            released = tag;
            if (Math.Abs(Left-realX)<30 && Math.Abs(Top - realY) < 30)
            {
                Left = realX;
                Top = realY;
            }
            this.Parent.Invalidate(); // 讓父容器重繪
        }
    }

}
