using System;
using System.Collections.Generic;
using System.Text;

namespace autopark
{
    abstract class Car
    {
        public string car_brand;
        public string reg_number;
        public string status;

        public Car()
        {
            this.car_brand = "Audi A5";
            this.reg_number = "6565 KK-4";
            this.status = "Свободна";
        }
        public Car(string car_brand, string reg_number)
        {
            this.car_brand = car_brand;
            this.reg_number = reg_number;
            this.status = "Свободна";
        }
        
        public virtual string GetInfo()
        {
            return $"Марка машины: {car_brand}" +
                    $"\nРегистрационный номер: {reg_number}";
            
        }
        public void ChangeStatus()
        {
            if (this.status == "Свободна") this.status = "Занята";
            else this.status = "Свободна";
        }
        public void SendFotRepair()
        {
            this.status = "В ремонте";
        }
        public void PickUpFromRepair()
        {
            this.status = "Свободна";
        }
        public void PutOnOrder()
        {
            if (this.status == "Свободна")
            {
                this.status = "Занята";
                Console.WriteLine("\nМашина закреплена за данным закакзом."); 
            }
            else if (this.status == "Занята")
            {
                Console.WriteLine("\nК сожалению, в данный момент выбранная машина выполняет заказ.");
            }
            else
            {
                Console.WriteLine("\nК сожалению, в данный момент выбранная машина находится в ремонте.");
            }
        }
        public void StatusFree()
        {
            this.status = "Свободна";
        }
    }
}
