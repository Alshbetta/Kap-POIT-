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
    public partial class AddValue : Form
    {
        RegistryKey selected = Registry.LocalMachine;

        public AddValue(RegistryKey selected)
        {
            InitializeComponent();
            this.selected = selected;
            comboBox1.Items.Add("Строковое значение");
            comboBox1.Items.Add("Целое число");
            comboBox1.Items.Add("Число с плавающей точкой");
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text.Trim() == "" || textBox1.Text == null)
            {
                MessageBox.Show("Введите имя");
            }
            else
            {
                if (comboBox1.Text == "" || comboBox1.Text == null) MessageBox.Show("Выберете тип значения");
                else
                {
                    if (textBox2.Text.Trim() == "" || textBox2.Text == null) MessageBox.Show("Введите значение");
                    else
                    {
                        switch(comboBox1.Text)
                        {
                            case "Целое число":
                                if (Int32.TryParse(textBox2.Text.Trim(), out int value))
                                {
                                    selected.SetValue(textBox1.Text.Trim(), value);//ошибка System.UnauthorizedAccessException
                                    Form1 f1 = new Form1();
                                    f1.Show();
                                    this.Hide();
                                }
                                else MessageBox.Show("Значение не соответствует выбранному типу.");
                                break;
                            case "Строковое значение":
                                selected.SetValue(textBox1.Text.Trim(), textBox2.Text.Trim());
                                Form1 f2 = new Form1();
                                f2.Show();
                                this.Hide();
                                break;
                            case "Число с плавающей точкой":
                                if (Double.TryParse(textBox2.Text.Trim(), out double value1))
                                {
                                    selected.SetValue(textBox1.Text.Trim(), value1);
                                    Form1 f3 = new Form1();
                                    f3.Show();
                                    this.Hide();
                                }
                                else MessageBox.Show("Значение не соответствует выбранному типу.");
                                break;
                        }

                    }
                }
            }
        }
    }
}
