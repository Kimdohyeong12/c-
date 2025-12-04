using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_1
{
    public partial class Form1 : Form
    {
        int cnt;
        public Form1()
        {
            InitializeComponent();
            cnt = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Text = "당신의 취미는?";
            button2.BackColor = Color.Green;


            cnt += 1;

            Random rand = new Random();
            int r = rand.Next(0, 256);

            if (cnt == 1)
            {
                cnt = 1;
            }
            else if (cnt == 2)
            {
                cnt = 2;
            }
            else if (cnt == 3)
            {
                cnt = 3;
            }

            button2.Text = cnt.ToString();

        }
        private void button2_Click(object sender, EventArgs e)
        {
            button2.Text = "당신이 좋아하는 것은?";
            button1.BackColor = Color.Red;

            cnt += 1;

            Random rand = new Random();
            int r = rand.Next(0, 256);

            if(cnt == 1)
            {
                cnt = 1;
            }
            else if(cnt == 2)
            {
                cnt = 2;
            }
            else if(cnt == 3)
            {
                cnt = 3;
            }

            button1.Text = cnt.ToString();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            button3.Text = "당신이 어제 마지막으로 먹은 것은?";
            button4.BackColor = Color.Yellow;


            cnt += 1;

            Random rand = new Random();
            int r = rand.Next(0, 256);

            if (cnt == 1)
            {
                cnt = 1;
            }
            else if (cnt == 2)
            {
                cnt = 2;
            }
            else if (cnt == 3)
            {
                cnt = 3;
            }

            button4.Text = cnt.ToString();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            button4.Text = "당신이 즐겨마시는 음료는?";
            button3.BackColor = Color.Blue;


            cnt += 1;

            Random rand = new Random();
            int r = rand.Next(0, 256);

            if (cnt == 1)
            {
                cnt = 1;
            }
            else if (cnt == 2)
            {
                cnt = 2;
            }
            else if (cnt == 3)
            {
                cnt = 3;
            }

            button3.Text = cnt.ToString();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            button5.Text = "당신이 어제 자기전에 했던 것은?";
            button6.BackColor = Color.YellowGreen;


            cnt += 1;

            Random rand = new Random();
            int r = rand.Next(0, 256);

            if (cnt == 1)
            {
                cnt = 1;
            }
            else if (cnt == 2)
            {
                cnt = 2;
            }
            else if (cnt == 3)
            {
                cnt = 3;
            }

            button6.Text = cnt.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            button6.Text = "당신이 읽은 책중에 가장 인상 깊었던 책은?";
            button5.BackColor = Color.Violet;


            cnt += 1;

            Random rand = new Random();
            int r = rand.Next(0, 256);

            if (cnt == 1)
            {
                cnt = 1;
            }
            else if (cnt == 2)
            {
                cnt = 2;
            }
            else if (cnt == 3)
            {
                cnt = 3;
            }

            button5.Text = cnt.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            button7.Text = "당신이 본 영화 중애서 재미있었던 것은?";
            button8.BackColor = Color.CornflowerBlue;


            cnt += 1;

            Random rand = new Random();
            int r = rand.Next(0, 256);

            if (cnt == 1)
            {
                cnt = 1;
            }
            else if (cnt == 2)
            {
                cnt = 2;
            }
            else if (cnt == 3)
            {
                cnt = 3;
            }

            button8.Text = cnt.ToString();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            button8.Text = "모든 버튼을 누른 만큼 당신의 통장에 돈이 들어옵니다";
            button7.BackColor = Color.SkyBlue;


            cnt += 1;

            Random rand = new Random();
            int r = rand.Next(0, 256);

            if (cnt == 1)
            {
                cnt = 1;
            }
            else if (cnt == 2)
            {
                cnt = 2;
            }
            else if (cnt == 3)
            {
                cnt = 3;
            }

            button7.Text = cnt.ToString();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            button9.Text = "유감이네요~ 당신이 누른 버튼들은 당신의 통장에서 돈이 나가는 버튼이었습니다~ ";
            button9.BackColor = Color.IndianRed;


            cnt += 1;

            Random rand = new Random();
            int r = rand.Next(0, 256);

            if (cnt == 1)
            {
                cnt = 1;
            }
            else if (cnt == 2)
            {
                cnt = 2;
            }
            else if (cnt == 3)
            {
                cnt = 3;
            }

            button9.Text = cnt.ToString();
        }
    }
}
