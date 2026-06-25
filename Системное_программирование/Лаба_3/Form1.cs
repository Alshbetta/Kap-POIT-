using System;

namespace Лаба_3
{
    internal partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int q = 1;

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        //List<Thread> phEatThread = new List<Thread>();
        private const int PHILOSOPHER_COUNT = 5;

        private void button1_Click(object sender, EventArgs e)
        {
            var philosophers = InitializePhilosophers();
            philos1.BackColor = Color.Green;
            philos2.BackColor = Color.Green;
            philos3.BackColor = Color.Green;
            philos4.BackColor = Color.Green;
            philos5.BackColor = Color.Green;
            // Start dinner
            //Console.WriteLine("Dinner is starting!");

            // Spawn threads for each philosopher's eating cycle
            var philosopherThreads = new List<Thread>();
            foreach (var philosopher in philosophers)
            {
                var philosopherThread = new Thread(() => { EatAll(philosopher); });
                philosopherThreads.Add(philosopherThread);
                philosopherThread.Start();
            }

            // Wait for all philosopher's to finish eating
            /*foreach (var thread in philosopherThreads)
            {
                thread.Join();
            }*/

            /*List<ListBox> boxes = new() { philos1, philos2, philos3, philos4, philos5};
            
            var philosophers = new Philosophers().InitializePhilosophers();
            foreach (var ph in philosophers)
            {
                phEatThread.Add(new Thread(() =>
                {
                    for (var i = 0; ; ++i)
                    {
                        var durationBeforeRequstEatPermission = 1000;
                        try
                        {
                            ph.AquireEatPermissionSlip.Wait();

                            bool isOkToEat;
                            lock (Sync)
                            {
                                isOkToEat = IsForksAvailable(ph);
                                if (isOkToEat)
                                    AquireForks(ph);
                            }

                            if (isOkToEat)
                            {
                                PhilosopherEat(ph);
                                Action action = () => { };
                                switch (ph.Name)
                                {
                                    case 1:
                                        action = () => philos1.BackColor = Color.Red;
                                        break;
                                    case 2:
                                        action = () => philos2.BackColor = Color.Red;
                                        break;
                                    case 3:
                                        action = () => philos3.BackColor = Color.Red;
                                        break;
                                    case 4:
                                        action = () => philos4.BackColor = Color.Red;
                                        break;
                                    case 5:
                                        action = () => philos5.BackColor = Color.Red;
                                        break;
                                }
                                Invoke(action);
                                ReleaseForks(ph);
                                action = () => { };
                                switch (ph.Name)
                                {
                                    case 1:
                                        action = () => philos1.BackColor = Color.Green;
                                        break;
                                    case 2:
                                        action = () => philos2.BackColor = Color.Green;
                                        break;
                                    case 3:
                                        action = () => philos3.BackColor = Color.Green;
                                        break;
                                    case 4:
                                        action = () => philos4.BackColor = Color.Green;
                                        break;
                                    case 5:
                                        action = () => philos5.BackColor = Color.Green;
                                        break;
                                }
                                Invoke(action);
                            }
                        }
                        catch (Exception ex)
                        {
                            throw;
                        }
                        finally
                        {
                            ph.AquireEatPermissionSlip.Release();
                        }
                        Thread.Sleep(durationBeforeRequstEatPermission);
                    }
                }));
                
            }
            foreach (var th in phEatThread)
            {
                th.Start();
            }*/

            /*List<Philosopher> philosophers = new List<Philosopher>();
            for (int i = 0; i < 6; i++)
            {
                if (i == 0)
                {
                    philosophers.Add(new Philosopher());
                }
                else
                {
                    philosophers.Add(new Philosopher());
                }
            }
            foreach (var philosopher in philosophers)
            {
                philosopher.LeftFork = philosopher.LeftPhilosopher(philosophers).RightFork ?? new Fork();
                philosopher.RightFork = philosopher.RightPhilosopher(philosophers).LeftFork ?? new Fork();
            }
            foreach (Philosopher philosopher in philosophers)
            {
                Thread thread = new Thread(() =>
                {
                    while (q == 1)
                    {
                        switch (philosopher.Id)
                        {
                            case 0:
                                {
                                    philosopher.MainActions(philos1);
                                    break;
                                }
                            case 1:
                                {
                                    philosopher.MainActions(philos2);
                                    break;
                                }
                            case 2:
                                {
                                    philosopher.MainActions(philos3);
                                    break;
                                }
                            case 3:
                                {
                                    philosopher.MainActions(philos4);
                                    break;
                                }
                            case 4:
                                {
                                    philosopher.MainActions(philos5);
                                    break;
                                }
                            case 5:
                                {
                                    philosopher.MainActions(philos6);
                                    break;
                                }
                        }
                    }
                });
                thread.Start();
            }*/
        }

        public readonly int _maxThinkDuration = 7000;
        public readonly int _minThinkDuration = 2000;

        public void EatAll(Philosopher ph)
        {
            // Cycle through thinking and eating until done eating.
            this.Think(ph);
            if (this.PickUp(ph))
            {
                // Chopsticks acquired, eat up
                this.Eat(ph);

                // Release chopsticks
                this.PutDownLeft(ph);
                this.PutDownRight(ph);
            }
        }

        private bool PickUp(Philosopher ph)
        {
            // Try to pick up the left chopstick
            if (Monitor.TryEnter(ph.LeftFork))
            {
                //Console.WriteLine(this.Name + " picks up left chopstick.");

                // Now try to pick up the right
                if (Monitor.TryEnter(ph.RightFork))
                {
                    //Console.WriteLine(this.Name + " picks up right chopstick.");

                    // Both chopsticks acquired, its now time to eat
                    return true;
                }
                else
                {
                    // Could not get the right chopstick, so put down the left
                    this.PutDownLeft(ph);
                }
            }

            // Could not acquire chopsticks, try again
            return false;
        }

        private void Eat(Philosopher ph)
        {
            ph.State = State.Eating;
            //_timesEaten++;
            Action action = () => { };
            switch (ph.Name)
            {
                case 1:
                    action = () => philos1.BackColor = Color.Red;
                    break;
                case 2:
                    action = () => philos2.BackColor = Color.Red;
                    break;
                case 3:
                    action = () => philos3.BackColor = Color.Red;
                    break;
                case 4:
                    action = () => philos4.BackColor = Color.Red;
                    break;
                case 5:
                    action = () => philos5.BackColor = Color.Red;
                    break;
            }
            Invoke(action);
            Random eatingDuration = new Random();
            Thread.Sleep(eatingDuration.Next(_maxThinkDuration) + _minThinkDuration);
            //Console.WriteLine(this.Name + " eats.");
        }

        private void PutDownLeft(Philosopher ph)
        {
            Monitor.Exit(ph.LeftFork);
            //Console.WriteLine(this.Name + " puts down left chopstick.");
        }

        private void PutDownRight(Philosopher ph)
        {
            Monitor.Exit(ph.RightFork);
            //Console.WriteLine(this.Name + " puts down right chopstick.");
        }


        private void Think(Philosopher ph)
        {
            ph.State = State.Thinking;
            Action action = () => { };
            switch (ph.Name)
            {
                case 1:
                    action = () => philos1.BackColor = Color.Green;
                    break;
                case 2:
                    action = () => philos2.BackColor = Color.Green;
                    break;
                case 3:
                    action = () => philos3.BackColor = Color.Green;
                    break;
                case 4:
                    action = () => philos4.BackColor = Color.Green;
                    break;
                case 5:
                    action = () => philos5.BackColor = Color.Green;
                    break;
            }
            Invoke(action);
        }

        private static List<Philosopher> InitializePhilosophers()
        {
            // Construct philosophers
            var philosophers = new List<Philosopher>(PHILOSOPHER_COUNT);
            for (int i = 0; i < PHILOSOPHER_COUNT; i++)
            {
                philosophers.Add(new Philosopher(philosophers, i));
            }

            // Assign chopsticks to each philosopher
            foreach (var philosopher in philosophers)
            {
                // Assign left chopstick
                philosopher.LeftFork = philosopher.LeftPhilosopher.RightFork ?? new Fork();

                // Assign right chopstick
                philosopher.RightFork = philosopher.RightPhilosopher.LeftFork ?? new Fork();
            }

            return philosophers;
        }
        /*readonly object Sync = new();

        /*public void EatingHabit(List<ListBox> boxes, Philosopher ph)
        {
            

            
            
        }

        private bool IsForksAvailable(Philosopher ph)
        {
            lock (Sync)
            {
                if (ph.LeftFork.IsInUse)
                {
                    return false;
                }

                if (ph.RightFork.IsInUse)
                {
                    return false;
                }
            }

            return true;
        }

        private void PhilosopherEat(Philosopher ph)
        {
            var eatingDuration = ph._rnd.Next(ph._minThinkDuration, ph._maxThinkDuration);

            Thread.Sleep(eatingDuration);

            ++ph.EatCount;
        }

        private void AquireForks(Philosopher ph)
        {
            lock (Sync)
            {
                ph.LeftFork.IsInUse = true;
                ph.RightFork.IsInUse = true;
            }
        }

        void ReleaseForks(Philosopher ph)
        {
            lock (Sync)
            {
                ph.LeftFork.IsInUse = false;
                ph.RightFork.IsInUse = false;
            }
        }

        */

        private void button2_Click(object sender, EventArgs e)
        {
            q = -1;
        }

        internal class Philosopher
        {
            /*public Philosopher(int name, Fork leftFork, Fork rightFork, Philosophers allPhilosophers)
            {
                Name = name;
                LeftFork = leftFork;
                RightFork = rightFork;

                _rnd = new Random(Name);
            }

            public readonly SemaphoreSlim AquireEatPermissionSlip = new(2);

            public int Name { get; }

            public Fork LeftFork { get; }

            public Fork RightFork { get; }

            public int EatCount { get; set; }

            public readonly Random _rnd;

            public readonly int _maxThinkDuration = 7000;
            public readonly int _minThinkDuration = 2000;*/
            //private const int TIMES_TO_EAT = 5;
            //private int _timesEaten = 0;
            private readonly List<Philosopher> _allPhilosophers;
            private readonly int _index;

            public Philosopher(List<Philosopher> allPhilosophers, int index)
            {
                _allPhilosophers = allPhilosophers;
                _index = index;
                this.Name =  _index;
                this.State = State.Thinking;
            }

            public int Name { get; private set; }
            public State State { get; set; }
            public Fork LeftFork { get; set; }
            public Fork RightFork { get; set; }

            public Philosopher LeftPhilosopher
            {
                get
                {
                    if (_index == 0)
                        return _allPhilosophers[_allPhilosophers.Count - 1];
                    else
                        return _allPhilosophers[_index - 1];
                }
            }

            public Philosopher RightPhilosopher
            {
                get
                {
                    if (_index == _allPhilosophers.Count - 1)
                        return _allPhilosophers[0];
                    else
                        return _allPhilosophers[_index + 1];
                }
            }

        }

        public enum State
        {
            Thinking = 0,
            Eating = 1
        }
    }


}