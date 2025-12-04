using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_4
{
    public partial class Form1 : Form
    {
        //int[] ages;
        public Form1()
        {
            InitializeComponent();
            button1.Text = "배열 값 가져오기";

            // int[] ages = new int[] { 20, 22, 25, 30 };
           // ages = new int[] { 20, 22, 25, 30 };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // tot는 총 인원, count는 25살 이하
            int tot, count;

            //int[] ages = new int[] { 20, 22, 25, 30 };
            // MessageBox.Show("첫번째 값 :" + ages[0].ToString());
            // textBox1.Text = "첫번째 값 :" + ages[0].ToString();
            // textBox1.Text = "배열의 크기 :" + ages[0];

            //배열 선언 및 초기화
            int[] ages = new int[10];
            ages = new int[] { 20, 22, 25, 30, 45, 57, 65, 72, 85, 95 };

            // string msg = "배열의 모든 값 :";
            // string msg = "배열의 크기 :" + ages.Length;
            // textBox1.Text = msg;
            //return;

            // 총 인원
            tot = ages.Length;

            
            count = 0;

            string msg = "25살 이하 :";

            for (int i = 0; i < ages.Length; i++)
            {
               // msg += ages[i].ToString() + "-";
               // textBox1.Text = msg;

                if( ages[i] <= 25)
                {
                    // 25살 이하의 인원 카운터
                    count = count + 1;

                    if (i == ages.Length - 1)
                    {
                        // 아무것도 하지 않음
                        msg += ages[i].ToString();

                    }

                    else
                    {
                        msg += ages[i].ToString();
                        msg += "-";
                    }
                }
            }

            textBox1.Text = "25살 인원은?" + count.ToString() + '명';

            // 반올림으로 소수점을 제거하지만 생략해도 무방

            double progress;
            progress = (double)count / tot * 100;
            progressBar1.Value = (int)progress;
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}
