namespace Лаба_5
{
    public partial class Form1 : Form
    {
        public int numOfTasks = 0;
        public double timeQuantum = 0;
        int q = -1;
        public List<Task> queue = new List<Task>();

        public Form1()
        {
            InitializeComponent();
            trackBar1.Hide();
            label1.Hide();
            buttonNum.Hide();
            textTime.Hide();
            buttonTime.Hide();
            comboBox.Hide();
            textTimeTask.Hide();
            buttonTimeOk.Hide();
        }

        public Form1( Task task)
        {
            InitializeComponent();
            trackBar1.Hide();
            label1.Hide();
            buttonNum.Hide();
            textTime.Hide();
            buttonTime.Hide();
            comboBox.Hide();
            textTimeTask.Hide();
            buttonTimeOk.Hide();
            queue.Add(task);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            trackBar1.Show();
            buttonNum.Show();
            label1.Show();
            label1.Text = String.Format("Текущее значение: 2");
            trackBar1.Scroll += trackBar1_Scroll;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            numOfTasks = trackBar1.Value;
            for (int i = 0; i < numOfTasks; i++)
            {
                queue.Add(new Task());
            }
            label1.Hide();
            trackBar1.Hide();
            buttonNum.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            buttonTime.Show();
            textTime.Show();
        }

        private void buttonTime_Click(object sender, EventArgs e)
        {
            timeQuantum = Double.Parse(textTime.Text);
            textTime.Hide();
            buttonTime.Hide();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (timeQuantum == 0)
            {
                MessageBox.Show("Введите размер кванта времени выполнения");
                textTime.Show();
                buttonTime.Show();
            }
            else
            {
                while(queue.Count > 0)
                {
                    foreach(Task task in queue)
                    {
                        TimerCallback tmc = new TimerCallback(TaskTimer);
                        System.Threading.Timer tm = new System.Threading.Timer(TaskTimer, 1, 0, (int)(timeQuantum*1000));
                        while (q == -1) ;
                    }
                }
            }
        }

        private void TaskTimer(object obj) 
        {
            q = 1;
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            label1.Text = String.Format("Текущее значение: {0}", trackBar1.Value);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string line;
            for (int i = 0; i < numOfTasks; i++)
            {
                line = String.Format("Задание {0}", i + 1);
                comboBox.Items.Add(line);
            }
            comboBox.Items.Add("Все");
            comboBox.Show();

        }

        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox.Text == "Все")
            {
                ChangeTime changeTime = new ChangeTime(numOfTasks);
                changeTime.ShowDialog();
            }
            else
            {
                buttonTimeOk.Show();
                textTimeTask.Show();
            }
        }

        private void buttonTimeOk_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < numOfTasks; i++)
            {
                if (comboBox.Text == String.Format("Задание {0}", i + 1))
                {
                    queue[i].Timer = double.Parse(textTimeTask.Text) * 1000;
                }
            }/*
            if (comboBox.Text == "Задание 1")
            {
                ;
            }
            else if (comboBox.Text == "Задание 2")
            {
                PriceBox.Text = "23";
            }
            else if (comboBox.Text == "Задание 3")
            {
                PriceBox.Text = "54";
            }
            else if (comboBox.Text == "Задание 4")
            {
                PriceBox.Text = "27";
            }
            else if (comboBox.Text == "Задание 5")
            {
                PriceBox.Text = "48";
            }
            else if (comboBox.Text == "Задание 6")
            {
                PriceBox.Text = "64";
            }
            else if(comboBox.Text == "Задание 7")
            {
                PriceBox.Text = "48";
            }
            else if (comboBox.Text == "Задание 8")
            {
                PriceBox.Text = "64";
            }
            else if (comboBox.Text == "Задание 9")
            {
                PriceBox.Text = "48";
            }
            else if (comboBox.Text == "Задание 10")
            {
                PriceBox.Text = "64";
            }*/
        }

        private void buttonAddTask_Click(object sender, EventArgs e)
        {
            
        }
    }
}