using System;
using System.Collections.Generic;
using System.Text;

// грузовые

namespace autopark
{
    class Freight: Car
    {
        public double load_capacity;
        public Freight() : base()
        {
            this.load_capacity = 5; //в тоннах
        }
        public Freight(string car_brand, string reg_number, int load_capacity) : base(car_brand, reg_number)
        {
            this.load_capacity = load_capacity;
        }
        public override string GetInfo()
        {
            string info = base.GetInfo() + $"\nГрузоподъёмность: {this.load_capacity}";
            return info;
        }
    }
}
