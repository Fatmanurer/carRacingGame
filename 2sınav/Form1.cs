using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2sınav
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Araba oyunu";
            this.Size = new Size(1400, 800);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnAraba1.Location = new Point(0, 400);
            btnAraba2.Location = new Point(0, 600);
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Random rnd = new Random();
            btnAraba1.Left += rnd.Next(15, 40);
            btnAraba2.Left += rnd.Next(15, 40);
            if(btnAraba1.Left>=1100)
            {
                timer1.Stop();
                if(comboBox1.SelectedIndex==0)
                {
                    MessageBox.Show("Tahmininiz Tuttu yarısı kazandın 1.Araba");
                }
                else
                {
                    MessageBox.Show("Tahmininiz Tutmadı yarısı kaybettiniz 1.Araba");
                }

            }
            if(btnAraba2.Left>=1100)
            {
                timer1.Stop();
                if(comboBox1.SelectedIndex==1)
                {
                    MessageBox.Show("Tahmininiz Tuttu yarısı kazandın 2.Araba");
                }
                else
                {
                    MessageBox.Show("Tahmininiz Tutmadı yarısı kaybettiniz 2.Araba");
                }
            }
        }

        private void btnDur_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}
