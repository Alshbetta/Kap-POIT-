using System;
using System.Collections.Generic;
using System.Text;

namespace laba_5
{
    class Player
    {
        public string name;
        public int position;
        public int distance = 0;
        public Player(string name)
        {
            this.name = name;
            this.position = 0;
        }

        public void Move(int steps, int size)
        {
            if (position != 0) distance = distance + Math.Abs(steps);
            else distance = 0;
            if (position + steps == 0 && distance != 0) position = size;
            else if (position + steps < 0) position = position + (steps % size);
            else if (position + steps > size) position = position + steps - size;
            else position = position + steps;

            if (position < 0) position += size;

            
        }
    }
}
