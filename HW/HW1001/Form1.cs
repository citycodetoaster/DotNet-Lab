using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace HW1007
{
    public partial class Form1 : Form
    {
        int z = 0;
        string text_9x9="";
        public Form1()
        {
            InitializeComponent();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            z++; 
            if (text_9x9 == "")
            {
                text_9x9 = "";
                for (int i = 1; i < 10; i++)
                {
                    for (int ii = 1; ii < 10; ii++)
                    {
                        if (ii == 1)
                        {
                            text_9x9 += ($"{i}x{ii}={i * ii} ");
                        }
                        else
                        {
                            text_9x9 += ($"{i}x{ii}={((i * ii) < 10 ? " " + (i * ii).ToString() : (i * ii).ToString())} ");
                        }
                    }
                    text_9x9 += "\n";
                }
                label1.Text = text_9x9;
            }
            
            if (z % 3 == 1)
            {
                label1.ForeColor = Color.Red;
            }
            else if (z % 3 == 2) { 
                label1.ForeColor = Color.Green;
            }
            else
            {
                label1.ForeColor = Color.Blue;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
