using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace лаба1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1.Введите необходимое количество пользоватлей в сети(от 1 до 100): ");
            int numOfUsers;
            bool corect = Int32.TryParse(Console.ReadLine(), out numOfUsers);
            while(!corect || (numOfUsers < 1 || numOfUsers > 100))
            {
                Console.WriteLine("Некорректные данные. Введите новое значение. ");
                corect = Int32.TryParse(Console.ReadLine(), out numOfUsers);
            }
            Console.WriteLine("Выберете необходимую пропускную способность:\n" +
                "1)10 Мбит/с;\n2)100 Мбит/с;\n3)1 Гбит/с;\n4)10 Гбит/с.");
            int point;
            corect = Int32.TryParse(Console.ReadLine(), out point);
            while (!corect)
            {
                Console.WriteLine("Некорректные данные. Введите новое значение. ");
                corect = Int32.TryParse(Console.ReadLine(), out point);
            }
            int bandwidth = 0;
            if (point < 1 || point > 4)
            {
                Console.WriteLine("Такого пункта нет. Введите другое значение. ");
                corect = Int32.TryParse(Console.ReadLine(), out point);
                while (!corect)
                {
                    Console.WriteLine("Некорректные данные. Введите новое значение. ");
                    corect = Int32.TryParse(Console.ReadLine(), out point);
                }
            }
            else
            {
                switch (point)
                {
                    case 1:
                        {
                            bandwidth = 10;
                            break;
                        }
                    case 2:
                        {
                            bandwidth = 100;
                            break;
                        }
                    case 3:
                        {
                            bandwidth = 1000;
                            break;
                        }
                    case 4:
                        {
                            bandwidth = 10000;
                            break;
                        }
                }
            }
            Console.WriteLine("Введите сумму выделенных денежных средств: ");
            int money;
            corect = Int32.TryParse(Console.ReadLine(), out money);
            while (!corect || money != Math.Abs(money))
            {
                Console.WriteLine("Некорректные данные. Введите новое значение. ");
                corect = Int32.TryParse(Console.ReadLine(), out money);
            }
            int router = 0;
            int switchboard = 0;
            var equipment = new List<string>();
            StreamReader file = new StreamReader("D:\\Универ\\КСиС\\лаба1\\список_оборудования.txt");
            //String line = file.ReadLine();
            
            while (!file.EndOfStream)
            {
                string ln = file.ReadLine();
                string[] partsOfLine = ln.Split('\\');
                partsOfLine = partsOfLine.Where(x => x != "").ToArray();
                if (partsOfLine.Length == 5 || partsOfLine.Length == 4)
                {
                    if (Int32.Parse(partsOfLine[1].Trim().Split(" ")[0]) == bandwidth)
                    {
                        if (partsOfLine[0].Contains("Маршрутизатор"))
                        {
                            router++;
                            if (router == 1)
                            {
                                equipment.Add(partsOfLine[0]);
                            }
                        }
                        else
                        {
                            switchboard++;
                            if (switchboard == 1)
                            {
                                equipment.Add(partsOfLine[0]);
                            }
                        }
                        

                    }

                }
                else
                {
                    if (partsOfLine[0].Contains("Кабель Enthernet"))
                    {
                        equipment.Add(partsOfLine[0]);
                        break;
                    }
                }
            }
            file.Close();
            StreamReader fl = new StreamReader("D:\\Универ\\КСиС\\лаба1\\список_оборудования.txt");
            
            int countR = 0;
            int countS = 0;
            int sum1 = 0;
            int sum2 = 0;
            int sum3 = 0;
            string line1 = "";
            string line2 = "";
            string line3 = "";
            int z = 0;
            while (!fl.EndOfStream)
            {
                string line = fl.ReadLine();
                if (line.Contains(equipment[z]))
                {
                    string[] partsOfLine = line.Split('\\');
                    partsOfLine = partsOfLine.Where(x => x != "").ToArray();
                    int q = 0;
                    int i = 1;
                    while (q == 0)
                    {
                        if (partsOfLine.Length == 5 || partsOfLine.Length == 4)
                        {
                            if (Int32.Parse(partsOfLine[2].Trim().Split(" ")[0]) * i >= numOfUsers)
                            {
                                if (partsOfLine[0].Contains("Маршрутизатор"))
                                {
                                    sum1 = Int32.Parse(partsOfLine[3].Trim().Split(" ")[0]) * i;
                                    line1 = line; countR = i; z++;
                                    q = 1;
                                }
                                else
                                {
                                    sum2 = Int32.Parse(partsOfLine[3].Trim().Split(" ")[0]) * i;
                                    line2 = line; countS = i; z++;
                                    q = 1;
                                }
                            }
                            i++;
                        }
                        else
                        {
                            line3 = line;
                            q = 1; 
                            sum3 = Int32.Parse(partsOfLine[2].Trim().Split(" ")[0]) * numOfUsers;
                            break;
                        }
                    }
                }
            }
            if((sum1 + sum2 + sum3) <= money)
            {
                Console.WriteLine("Подходящее оборудование: \n" +
                    "1." + line1 + " х" + countR +
                    ";\n2." + line2 + " х" + countS +
                    ";\n3." + line3 + " х" + numOfUsers + ".\nИтоговая сумма набора: " + (sum1 + sum2 + sum3));
            }
            else
            {
                Console.WriteLine("У вас недостаточно средств. Не хватает " + ( (sum1 + sum2 + sum3) - money));
            }
        }
    }
}
