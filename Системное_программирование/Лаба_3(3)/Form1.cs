using System.Media;

namespace Лаба_3_3_
{
    public partial class Form1 : Form
    {
        private int turn = 0;
        private double numberSq;
        private char symbol;
        private int f = -1;
        private int q = -1;

        public Form1()
        {
            Form2 form2 = new Form2();
            form2.Show();
            InitializeComponent();
            label1.Hide();
            numberText.Hide();
            buttonEnter.Hide();
            buttonEnter2.Hide();
            label3.Hide();
            symbolBox.Hide();
            numSquare.Text = "";
            label5.Hide();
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
                while (turn != 0) ;
                Action action = () =>
                {
                    labelPr1State.Text = "Критическая область.";
                    label1.Show();
                    numberText.Show();
                    buttonEnter.Show();
                };
                Invoke(action);
                while (q == -1) ;
                action = () =>
                {
                    label1.Hide();
                    numberText.Clear();
                    numberText.Hide();
                    buttonEnter.Hide();
                    q = -1;
                };
                Invoke(action);
                turn = 1;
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
                while (turn != 1) ;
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
                turn = 0;
                action = () =>
                {
                    labelPr2State.Text = "Некритическая область.";
                    label5.Show();
                    label5.Text = Convert.ToChar((int)symbol + 2).ToString();
                };
                Invoke(action);
            }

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

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}