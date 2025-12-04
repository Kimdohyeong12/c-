using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_2
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();


            comboBox1.Items.Add("미국");
            comboBox1.Items.Add("브라질");

            checkBox1.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(textBox1.Text);
            //listBox1.Items.Add(comboBox1.Text);
            textBox1.Clear();
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //listBox1.Items.Remove("textBox1.Text");
            //listBox1.Items.Remove(comboBox1.Text);

            MessageBox.Show("선택된 아이템: " + listBox1.SelectedIndex);
            
            //listbox1에 선택된 아이템을 index에 삭제
            //listBox1.Items.Remove(listBox1.SelectedIndex);
            listBox1.Items.RemoveAt(listBox1.SelectedIndex);


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //checkBox1.Checked = false;

            if (checkBox1.Checked)
            {
                MessageBox.Show("체크박스가 선택되었습니다.");
            }
            else
            {
                MessageBox.Show("체크박스가 선택되지 않았습니다.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            radioButton1.Checked = true;
            radioButton2.Checked = true;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string str = "";
            //콤보박스에서 선택된 아이템을 가져오기
            str = listBox1.SelectedItem.ToString();

            //선택된 아이템을 listBox2에 추가
            listBox2.Items.Add(str);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //Enter키를 누르면 listBox1에 텍스트 추가
            //if (e.KeyCode == Keys.Enter)
            //{
            //    listBox1.Items.Add(textBox1.Text);
            //    textBox1.Clear();
            //}
        }

        private void listBox1_KeyDown(object sender, KeyEventArgs e)
        {
            //Delete키를 누르면 선택된 아이템 삭제
            if (e.KeyCode == Keys.D)
            {
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            }
        }
    }
}
