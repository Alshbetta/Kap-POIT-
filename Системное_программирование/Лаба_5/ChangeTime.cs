using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Лаба_5
{
    public partial class ChangeTime : Form
    {
        public ChangeTime(int numOfTask)
        {
            InitializeComponent();
        }

        private void ChangeTime_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Int32.TryParse(textBox1.Text, out int number))
            {
                Task task = new Task(number);
                Form1 form1 = new Form1(task);
                this.Hide();
            }
            else
            {
                MessageBox.Show("Введены некорректные данные.");
                textBox1.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
        }
    }
}
