using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProgram
{
    class ComparerByName : IComparer<Students>  //по длине имени
    {
        public int Compare(Students? p1, Students? p2)
        {
            if (p1 is null || p2 is null)
                throw new ArgumentException("Некорректное значение параметра");
            return p1.name.Length - p2.name.Length;
        }
    }
     
    class ComparerByAge : IComparer<Students> //по возрасту
    {
        public int Compare(Students? p1, Students? p2)
        {
            if (p1 is null || p2 is null)
                throw new ArgumentException("Некорректное значение параметра");
            return p2.year_of_birth.CompareTo(p1.year_of_birth);
        }
    }
    class Students
    {
        public string last_name;
        public string name;
        public int year_of_birth;
        public string adress;
        public int[] marks;
        public Students(string last_name, string name, int year_of_birth, string adress, int[] marks)
        {
            this.last_name = last_name;
            this.name = name;
            this.year_of_birth = year_of_birth;
            this.adress = adress;
            this.marks = marks;
        }



        class Program
        {
            static public Students[] Input()
            {
                StreamReader f = new StreamReader(@"D:\КПО_лабы\demo_kr\input.txt");
                int n = System.IO.File.ReadAllLines(@"D:\КПО_лабы\demo_kr\input.txt").Length;
                string last_name;
                string name;
                int[] mark = new int[3];
                Students[] ar = new Students[n];
                for (int i = 0; i < n; i++)
                {
                    string[] text = f.ReadLine().Split(' ');
                    last_name = text[0];
                    name = text[1];
                    for (int m = 0; m < 3; m++)
                    {
                        mark[m] = int.Parse(text[3 + m]);
                    }
                    int year = int.Parse(text[2]);
                    ar[i] = new Students(last_name, name, year, "Домбровского 53,75", mark);
                }
                return ar;
            }


            static void Main()
            {
                using StreamWriter g = new StreamWriter(@"D:\КПО_лабы\demo_kr\output.txt");
                Students[] array = Input();
                Array.Sort(array, new ComparerByAge());
                for (int i = 0; i < array.Length; i++)
                {
                    Console.WriteLine($"{array[i].name }- {array[i].year_of_birth}");
                }
                for (int i = 0; i < array.Length; i++)
                {
                    g.WriteLine("{0} {1} {2} {3} {4} {5} ", array[i].last_name, array[i].name, array[i].year_of_birth, array[i].marks[0], array[i].marks[1], array[i].marks[2]);
                    
                }
            }
        }
    }
}
/*namespace demo
{
    
    struct Student : IComparable
    {
        string FullName;
        int Data;
        string Address;
        int Exam1;
        int Exam2;
        int Exam3;
        
        public Student(string FullName, int Data, string Address, int Exam1, int Exam2, int Exam3)
        {
            this.FullName = FullName;
            this.Data = Data;
            this.Address = Address;
            this.Exam1 = Exam1;
            this.Exam2 = Exam2;
            this.Exam3 = Exam3;
        }
        
        public int CompareTo(object obj)
        {
            Student person = (Student) obj;
            return this.FullName.CompareTo(person.FullName);
        }
 
        public override string ToString()
        {
            return String.Format("ФИО: {0}, год рождения - {1}, адрес: {2}, результаты сдачи экзаменов: {3}, {4}, {5}\n", FullName, Data, Address, Exam1, Exam2, Exam3);
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Student[] student = new Student[4];
            string[] fileData =  new string[3];
            string[] fileData2 = new string[4];
            int i = 0;
            int newSize = 0;
            string data1 = string.Empty;
            StreamReader file = new StreamReader(@"C:\Users\User\RiderProjects\demo\demo\bin\Debug\net6.0\input.txt");
            Console.WriteLine("Считывание из файла.");
            while ((data1 = file.ReadLine()) != null)
            {
                string fullname = string.Empty;
                int data = 0;
                int exam1 = 0;
                int exam2 = 0;
                int exam3 = 0;
                string address = "";
                fileData = data1.Split(", ".ToCharArray());
                
                fullname = fileData[0] + " " + fileData[1] + " " + fileData[2];
                data = Convert.ToInt32(fileData[3]);
                address = Convert.ToString(fileData[4]);
                exam1 = Convert.ToInt32(fileData[5]);
                exam2 = Convert.ToInt32(fileData[6]);
                exam3 = Convert.ToInt32(fileData[7]);
                
                   
                student[i] = new Student(fullname, data, address, exam1, exam2, exam3);
                i++;
            }
 
            foreach (Student p in student)
            {
                Console.Write(p.ToString());
            }
            
            Console.WriteLine();
            
            Array.Sort(student);

            for (int j = 0; j < fileData2.Length; j++)
            {
               
                fileData2[j] = student[j].ToString();
 
                if (!(fileData2[j] == null))
                {
                    newSize++;
                }
            }
 
            for (int j = 0; j < fileData2.Length - 1; j++)
            {
                string temp;
                if (fileData2[j] == null)
                {
                    temp = fileData2[j + 1];
                    fileData2[j + 1] = fileData2[j];
                    fileData2[j] = temp;
                }
            }
 
            Array.Resize(ref fileData2, newSize);
            File.WriteAllLines(@"C:\Users\User\RiderProjects\demo\demo\bin\Debug\net6.0\output.txt", fileData2);
            Console.WriteLine("Запись в файл завершенна.");
        }
    }
}*/
