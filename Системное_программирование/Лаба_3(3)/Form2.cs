using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Лаба_3_3_
{
    public partial class Form2 : Form
    {

        private int turn = 0;
        private double numberSq;
        private char symbol;
        bool[] interested = new bool[2] { false, false };
        private int f = 1;
        private int q = -1;
        private int c = 1;

        public Form2()
        {
            InitializeComponent();
            label1.Hide();
            numberText.Hide();
            buttonEnter.Hide();
            buttonEnter2.Hide();
            label3.Hide();
            symbolBox.Hide();
            label5.Hide();
            numSquare.Text = "";
            labelPr1State.Text = "Некритическая область.";
            labelPr2State.Text = "Некритическая область.";
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            Thread th1 = new Thread(() => { Thread1(); });
            Thread th2 = new Thread(() => { Thread2(); });
            th1.Start();
            th2.Start();
        }

        public void Thread1()
        {
            while (true)
            {
                while (c == -1 & interested[0] == true) ;
                while (interested[1] == true) ;
                Enter_region(0);
                Action action = () =>
                {
                    labelPr1State.Text = "Критическая область.";
                    label1.Show();
                    numberText.Show();
                    buttonEnter.Show();

                };
                Invoke(action);
                c = -1;
                while (q == -1) ;
                action = () =>
                {
                    this.label1.Hide();
                    numberText.Clear();
                    numberText.Hide();
                    buttonEnter.Hide();
                    q = -1;
                };
                Invoke(action);
                Leave_region(0);
                action = () =>
                {
                    labelPr1State.Text = "Некритическая область.";
                    numSquare.Text = Math.Pow(numberSq, 2).ToString();
                };
                Invoke(action);
            }

        }

        public void Thread2()
        {
            while (true)
            {
                while (c == 1 & interested[1] == false) ;
                while (interested[0] == true) ;
                Enter_region(1);
                Action action = () =>
                {

                    labelPr2State.Text = "Критическая область.";
                    buttonEnter2.Show();
                    label3.Show();
                    symbolBox.Show();
                };
                Invoke(action);
                while (f == -1) ;
                action = () =>
                {

                    buttonEnter2.Hide();
                    label3.Hide();
                    symbolBox.Hide();
                    symbolBox.Clear();
                    f = -1;
                };
                Invoke(action);
                Leave_region(1);
                c = 1;
                action = () =>
                {
                    labelPr2State.Text = "Некритическая область.";
                    label5.Show();
                    label5.Text = Convert.ToChar((int)symbol + 2).ToString();
                };
                Invoke(action);

            }
        }

        public void Enter_region(int process)
        {
            int other = 1 - process;
            interested[process] = true;
            turn = process;
            while (turn == process && interested[other] == true) ;
        }

        public void Leave_region(int process)
        {
            interested[process] = false;
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            numberSq = Double.Parse(numberText.Text);
            q = 1;
        }

        private void buttonEnter2_Click(object sender, EventArgs e)
        {
            symbol = char.Parse(symbolBox.Text);
            f = 1;
        }
    }
}
