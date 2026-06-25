using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба_3
{
    internal class Fork
    {
        /*public Fork(int name)
        {
            Name = name;
            IsInUse = false;
        }

        public int Name { get; }

        public bool IsInUse;*/
        private static int _count = 1;
        public string Name { get; private set; }

        public Fork()
        {
            this.Name = "Fork " + _count++;
        }
    }
}
