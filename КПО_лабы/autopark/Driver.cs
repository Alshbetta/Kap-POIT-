using System;
using System.Collections.Generic;
using System.Text;

namespace autopark
{
    class Driver: Worker
    {
        public int work_experience;
        public string status;

        public Driver() : base()
        {
            this.status = "Свободен";
            this.work_experience = 2;
        }
        public Driver(string last_name, string name, int year_born, int year_work) : base(last_name, name, year_born)
        {
            var yearNow = DateTime.Now.Year;
            this.work_experience = yearNow - year_work;
            this.status = "Свободен";
        }
        public override string GetInfo()
        {
            string info = base.GetInfo() + $"\nСтаж работы: {work_experience}\n" +
                                             $"Статус: {status}";
            return info;
        }
        public void ChangeStatus()
        {
            if (this.status == "Свободен") this.status = "Занят";
            else this.status = "Свободен";
        }
        public void PutOnOrder()
        {
            if (this.status == "Свободен")
            {
                this.status = "Занят";
                Console.WriteLine("\n\nВодитель выехал.");
            }
            else
            {
                Console.WriteLine("К сожалению, в данный момент выбранный водитель выполняет заказ.");
            }
        }
        public void GetStatus()
        {
            Console.WriteLine("\nСтатус выбранного водителя: " + this.status);
        }

     
    }
}
