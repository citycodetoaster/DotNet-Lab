using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HW1001_2
{
    public partial class Form1 : Form
    {
        int[] arr_int = Enumerable.Range(1, 25).ToArray();
        Random ran = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = CreateGraphics();
            Pen pen = new Pen(Color.Red, 2);
            Font font = new Font("新細明體", 16);
            Brush brush = Brushes.Blue;
            g.Clear(Color.White);

            int size=50;

            arr_int = arr_int.OrderBy(x => ran.Next()).ToArray();

            for (int i = 0; i < 25; i++)
            {
                g.DrawRectangle(pen, 30 + (i%5) * size, 50 + (i / 5) * size, size,size);
                string tex = arr_int[i].ToString();
                SizeF sizeT = g.MeasureString(tex, font);
                g.DrawString(tex, font, brush, 30 + (i % 5) * size + (size-sizeT.Width)/2, 50 + (i / 5) * size + (size - sizeT.Height)/2);
            }
            
        }
    }
}
