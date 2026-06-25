using System.Diagnostics;
using ZedGraph;
using System.Management;

namespace Лаба2
{
    public partial class Form1 : Form
    {
        GraphPane pane;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TimeWithoutMultithreading(double[] a, int K, int T)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            double[] b = new double[a.Length];
            for (int i = 0; i < a.Length; i++)
            {
                for (int j = 0; j < K; j++)
                    b[i] += Math.Pow(a[i], 1.789);
            }
            sw.Stop();
            PointPairList pointPairs = new PointPairList();
            PointPair pointPair = new PointPair(-1, sw.Elapsed.TotalSeconds);
            pointPairs.Add(pointPair);
            pointPairs.Add(new PointPair(T, sw.Elapsed.TotalSeconds));
            LineItem lineItem = pane.AddCurve("Без потоков", pointPairs, Color.Blue);
            zedGraphControl1.AxisChange();
            zedGraphControl1.Invalidate();
            //label6.Text = sw.Elapsed.TotalSeconds.ToString();

        }

        private void TimeWithChangeKMultihread(double[] a, int K, int dK, int T, int dT)
        {
            Stopwatch sw = new Stopwatch();
            PointPairList pointPairs = new PointPairList();
            double[] b = new double[a.Length];
            int N = a.Length;
            Thread[] ths = new Thread[T];
            int y = 0;
            while (y < K)
            {
                /*int x = N / T;
                if (N % T != 0)
                {
                    x++;
                }*/
                sw.Restart();
                for (int i = 0; i < T; i++)
                {
                    ths[i] = new Thread(() =>
                    {
                        for (int i = 0; i < a.Length; i++)
                        {
                            for (int j = 0; j < K; j++)
                                b[i] += Math.Pow(a[i], 1.789);
                        }
                    });
                    ths[i].Start();

                }
                for (int i = 0; i < T; i++)
                {
                    ths[i].Join();
                }
                sw.Stop();
                PointPair pointPair = new PointPair(y, sw.Elapsed.TotalSeconds);
                pointPairs.Add(pointPair);
                y += dK;
                
            }
            LineItem lineItem = pane.AddCurve("Изменение K с многопоточностью", pointPairs, Color.Green);
            zedGraphControl2.AxisChange();
            zedGraphControl2.Invalidate();
        }

        private void TimeWithChangeKOneThread(double[] a, int K, int dK, int T)
        {
            Stopwatch sw = new Stopwatch();
            PointPairList pointPairs = new PointPairList();
            double[] b = new double[a.Length];
            int N = a.Length;
            int y = 0;
            while (y < K)
            {
                sw.Start();
                for (int i = 0; i < a.Length; i++)
                {
                    for (int j = 0; j < K; j++)
                        b[i] += Math.Pow(a[i], 1.789);
                }
                sw.Stop();
                PointPair pointPair = new PointPair(y, sw.Elapsed.TotalSeconds);
                pointPairs.Add(pointPair);
                y += dK;
            }
            LineItem lineItem = pane.AddCurve("Изменение K без многопоточности", pointPairs, Color.Black);
            zedGraphControl2.AxisChange();
            zedGraphControl2.Invalidate();
        }

        static double[] ArrayBMulti(int x, int N, int p, int K, double[] a, double[] b)
        {
            //double[] b = new double[N];
            for (int i = x * (p - 1); i < x * p & i < N; i++)
            {
                for (int j = 0; j < K; j++)
                    b[i] += Math.Pow(a[i], 1.789);
            }
            Thread.Sleep(0);
            return b;
        }

        private double[] ArrayA(int N)
        {
            Random rm = new Random();
            double[] a = new double[N];
            for (int i = 0; i < N; i++)
            {
                a[i] = rm.NextDouble();
            }
            return a;
        }

        private void TimeWithMultithreading(double[] a, int K, int T, int dT, int N)
        {
            Stopwatch sw = new Stopwatch();
            double[] b = new double[N];
            PointPairList pointPairs = new PointPairList();
            Thread[] ths = new Thread[T];
            int j = 1;
            while (j <= T)
            {
                int x = N / j;
                if (N % j != 0)
                {
                    x++;
                }
                sw.Restart();
                for (int i = 0; i < j; i++)
                {
                    ths[i] = new Thread(() => { b = ArrayBMulti(x, N, i, K, a, b); });
                    ths[i].Start();

                }
                for (int i = 0; i < j; i++)
                {
                    ths[i].Join();
                }
                sw.Stop();
                PointPair pointPair = new PointPair(j, sw.Elapsed.TotalSeconds);
                pointPairs.Add(pointPair);

                j += dT;
            }
            LineItem lineItem = pane.AddCurve("Изменение количества потоков", pointPairs, Color.Red);
            zedGraphControl1.AxisChange();
            zedGraphControl1.Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int N;
            int K;
            int T;
            int dT;
            int dK;
            if (Int32.TryParse(textBox1.Text, out N) & Int32.TryParse(textBox3.Text, out K) &
                Int32.TryParse(textBox2.Text, out T) & Int32.TryParse(textBox4.Text, out dK) &
                Int32.TryParse(textBox5.Text, out dT))
            {
                double[] a = ArrayA(N);
                pane = zedGraphControl1.GraphPane;
                pane.YAxis.Scale.MajorStep = 0.05;
                pane.XAxis.Scale.MajorStep = dT;
                TimeWithMultithreading(a, K, T, dT, N);
                TimeWithoutMultithreading(a, K, T);
                pane = zedGraphControl2.GraphPane;
                TimeWithChangeKOneThread(a, K, dK, T);
                TimeWithChangeKMultihread(a, K, dK, T, dT);
            }
            else { MessageBox.Show("Введены некорректные данные."); }
            int coreCount = 0;
            label6.Text = string.Empty;
            foreach (var item in new
            System.Management.ManagementObjectSearcher("Select * from Win32_Processor").Get())
            {
                coreCount += int.Parse(item["NumberOfCores"].ToString());
            }

            var searcher = new ManagementObjectSearcher(
           "select MaxClockSpeed from Win32_Processor");
            foreach (var item in searcher.Get())
            {
                var clockSpeed = (uint)item["MaxClockSpeed"];
                label6.Text += clockSpeed.ToString() + " ";
            }

            label6.Text += coreCount.ToString();
        }
    }
}