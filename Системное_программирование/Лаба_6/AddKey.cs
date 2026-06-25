using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Лаба_6
{
    public partial class AddKey : Form
    {
        RegistryKey selected = Registry.LocalMachine;
        public AddKey(RegistryKey selected)
        {
            InitializeComponent();
            this.selected = selected;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "" || textBox1.Text == null)
            {
                MessageBox.Show("Введите название ключа.");
            }
            else
            {//System.UnauthorizedAccessException: 
                //System.UnauthorizedAccessException System.UnauthorizedAccessException
                try
                {
                    RegistryKey newOne = selected.CreateSubKey(textBox1.Text, true);
                    Form1 f1 = new Form1();
                    f1.Show();
                    this.Close();
                }
                catch (System.UnauthorizedAccessException) { MessageBox.Show("Отказано в доступе."); }
            }
        }
    }
}
