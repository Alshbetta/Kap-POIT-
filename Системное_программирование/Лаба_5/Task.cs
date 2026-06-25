using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба_5
{
    public class Task
    {
        static int num = 0;
        public int Id{ get; set; }
        public double Timer { get; set; }

        public Task(double timer) 
        {
            num++;
            this.Id = num;
            this.Timer = timer * 1000;
        }

        public Task()
        {
            num++;
            this.Id = num;
            this.Timer = 5000;
        }

    }
}
