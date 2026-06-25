using System;
using System.Collections.Generic;
using System.Text;

// легковые

namespace autopark
{
    class Passenger: Car
    {
        public int number_of_seats;

        public Passenger() : base()
        {
            this.number_of_seats = 4;
        }
        public Passenger(string car_brand, string reg_number, int number_of_seats) : base(car_brand, reg_number)
        {
            this.number_of_seats = number_of_seats;
        }
        public override string GetInfo()
        {
            string info = base.GetInfo() + $"\nКоличество мест: {number_of_seats}";
            return info;
        }
    }
}
