using System;
using System.Collections.Generic;
using System.Text;

namespace autopark
{
    abstract class Worker
    {
        public string last_name;
        public string name;
        public int age;

        public Worker()
        {
            this.last_name = "Иванов";
            this.name = "Иван";
            this.age = 27;
        }
        public Worker(string last_name, string name, int year_born)
        {
            this.last_name = last_name;
            this.name = name;
            var yearNow = DateTime.Now.Year;
            this.age = yearNow - year_born;
        }
        public virtual string GetInfo()
        {
            return $"Фамилия: {last_name}\n" +
                    $"Имя: {name}";
            
        }
        

    }
}
