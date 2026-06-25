using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Лаба_3
{
    internal  class Philosopher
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
            this.Name = string.Format("Philosopher {0}", _index);
            this.State = State.Thinking;
        }

        public string Name { get; private set; }
        public State State { get; private set; }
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

        public void EatAll()
        {
            // Cycle through thinking and eating until done eating.
            this.Think();
            if (this.PickUp())
            {
                // Chopsticks acquired, eat up
                this.Eat();

                // Release chopsticks
                this.PutDownLeft();
                this.PutDownRight();
            }
        }

        private bool PickUp()
        {
            // Try to pick up the left chopstick
            if (Monitor.TryEnter(this.LeftFork))
            {
                Console.WriteLine(this.Name + " picks up left chopstick.");

                // Now try to pick up the right
                if (Monitor.TryEnter(this.RightFork))
                {
                    Console.WriteLine(this.Name + " picks up right chopstick.");

                    // Both chopsticks acquired, its now time to eat
                    return true;
                }
                else
                {
                    // Could not get the right chopstick, so put down the left
                    this.PutDownLeft();
                }
            }

            // Could not acquire chopsticks, try again
            return false;
        }

        private void Eat()
        {
            this.State = State.Eating;
            //_timesEaten++;
            Console.WriteLine(this.Name + " eats.");
        }

        private void PutDownLeft()
        {
            Monitor.Exit(this.LeftFork);
            Console.WriteLine(this.Name + " puts down left chopstick.");
        }

        private void PutDownRight()
        {
            Monitor.Exit(this.RightFork);
            Console.WriteLine(this.Name + " puts down right chopstick.");
        }


        private void Think()
        {
            this.State = State.Thinking;
        }
    }

    public enum State
    {
        Thinking = 0,
        Eating = 1
    }


}

