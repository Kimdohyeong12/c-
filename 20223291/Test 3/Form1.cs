using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = true;
            checkBox2.Checked = false;

            if (checkBox1.Checked)
            {
                MessageBox.Show("정답!");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            checkBox2.Checked = true;
            checkBox1.Checked = false;

            if (checkBox2.Checked)
            {
                MessageBox.Show("오답!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Text = "대한민국의 광복은 1945년 8월 15일이다.";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            textBox2.Text = "바나나는 현재 대한민국에서도 생산하고 있다.";
        }
    }
}
