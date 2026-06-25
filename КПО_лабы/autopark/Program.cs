using System;

namespace autopark
{
    class Program
    {
        static void Main(string[] args)
        {
            Driver[] drivers = new Driver[5];
            drivers[0] = new Driver("Савостьян", "Олег", 1972, 2012);
            drivers[1] = new Driver("Уткин", "Юрий", 1971, 2015);
            drivers[2] = new Driver("Лабор", "Алексей", 2000, 2019);
            drivers[3] = new Driver("Баран", "Юрий", 1995, 2017);
            drivers[4] = new Driver("Игнатович", "Андрей", 1998, 2018);
            Passenger[] passangers = new Passenger[3];
            passangers[0] = new Passenger("Mercedes-Benz Sprinter II", "8682 AX-4", 12);
            passangers[1] = new Passenger("Hyundai H350 Микроавтобус", "7285 AT-4", 9);
            passangers[2] = new Passenger("Peugeot Expert II", "9109 BX-4", 10);
            Freight[] freights = new Freight[3];
            freights[0] = new Freight("KAMAZ 6511", "8567 AS-4", 10);
            freights[1] = new Freight("MAN TGS", "6243 IF-4", 25);
            freights[2] = new Freight("URAL 4320", "1469 VS-4", 5);
            int q = 0;
            while (q != -1)
            {
                Console.WriteLine("Меню:" + "\n1.Вывести информацию о видетелях;" +
                    "\n2.Вывести информацию о легковых машинах;" +
                    "\n3.Вывести информацию о грузовых машинах;" + "\n4.Выход");
                int action = Convert.ToInt32(Console.ReadLine());
                switch (action)
                {
                    case 1:
                        {
                            for (int i = 0; i < drivers.Length; i++)
                            {
                                Console.WriteLine((i + 1) + "." + drivers[i].GetInfo());
                            }
                            Console.WriteLine("\nВведите номер нужного водителя: ");
                            int x = Convert.ToInt32(Console.ReadLine());
                            ActionsDriver(drivers, x - 1);
                            break;
                        }
                    case 2:
                        {
                            for (int i = 0; i < passangers.Length; i++)
                            {
                                Console.WriteLine((i + 1) + "." + passangers[i].GetInfo());
                            }
                            Console.WriteLine("\nВведите номер нужного автомобиля: ");
                            int x = Convert.ToInt32(Console.ReadLine());
                            ActionsPassanger(passangers, x - 1);
                            break;
                        }
                    case 3:
                        {
                            for (int i = 0; i < freights.Length; i++)
                            {
                                Console.WriteLine((i + 1) + "." + freights[i].GetInfo());
                            }
                            Console.WriteLine("\nВведите номер нужного автомобиля: ");
                            int x = Convert.ToInt32(Console.ReadLine());
                            ActionsFreight(freights, x - 1);
                            break;
                        }
                    case 4:
                        {
                            q = -1;
                            break;
                        }
                    default:
                        Console.WriteLine("Такого пунка нет.");
                        break;
                }
            }


        }
        static void ActionsDriver(Driver[] drivers, int x)
        {
            int q = 0;
            while (q != -1)
            {
                Console.WriteLine("\nВыберете действие:" + "\n1.Отправить водителя на заказ;" +
                    "\n2.Посмотреть статус водителя" + 
                    "\n3.Изменить статус;" +
                    "\n4.Вывести информацию о данном водителе;" + "\n5.Выход");
                int action = Convert.ToInt32(Console.ReadLine());
                switch (action)
                {
                    case 1:
                        {
                            drivers[x].PutOnOrder();
                            break;
                        }
                    case 2:
                        {
                            drivers[x].GetStatus();
                            break;
                        }
                    case 3:
                        {
                            drivers[x].ChangeStatus();
                            break;
                        }
                    
                    case 4:
                        {
                            Console.WriteLine(drivers[x].GetInfo());
                            break;
                        }
                    case 5:
                        {
                            q = -1;
                            break;
                        }
                    default:
                        Console.WriteLine("Такого пунка нет.");
                        break;
                }
            }
            
        }
        static void ActionsPassanger(Passenger[] passengers, int x)
        {
            int q = 0;
            while (q != -1)
            {
                Console.WriteLine("\nВыберете действие:" + "\n1.Закрепить машину за заказ;" +
                    "\n2.Посмотреть статус машины" +
                    "\n3.Отправить машину в ремонт;" +
                    "\n4.Забрать машину с ремонта;" + "\n5.Пометить, что машина закончила выполнение заказа." +
                    "\n6.Посмотреть информацию о выбранной машине." + "\n7.Выход.");
                int action = Convert.ToInt32(Console.ReadLine());
                switch (action)
                {
                    case 1:
                        {
                            passengers[x].GetInfo();
                            break;
                        }
                    case 2:
                        {
                            Console.WriteLine("\nСтатус выбранной машины:" + passengers[x].status);
                            break;
                        }
                    case 3:
                        {
                            passengers[x].SendFotRepair();
                            break;
                        }

                    case 4:
                        {
                            passengers[x].PickUpFromRepair();
                            break;
                        }
                    case 5:
                        {
                            passengers[x].StatusFree();
                            break;
                        }
                    case 6:
                        {
                            Console.WriteLine(passengers[x].GetInfo());
                            break;
                        }
                    case 7:
                        {
                            q = -1;
                            break;
                        }
                    default:
                        Console.WriteLine("Такого пунка нет.");
                        break;
                }
            }
        }
        static void ActionsFreight(Freight[] freights, int x)
        {
            int q = 0;
            while (q != -1)
            {
                Console.WriteLine("\nВыберете действие:" + "\n1.Закрепить машину за заказ;" +
                    "\n2.Посмотреть статус машины" +
                    "\n3.Отправить машину в ремонт;" +
                    "\n4.Забрать машину с ремонта;" + "\n5.Пометить, что машина закончила выполнение заказа." +
                    "\n6.Посмотреть информацию о выбранной машине." + "\n7.Выход.");
                int action = Convert.ToInt32(Console.ReadLine());
                switch (action)
                {
                    case 1:
                        {
                            freights[x].GetInfo();
                            break;
                        }
                    case 2:
                        {
                            Console.WriteLine("\nСтатус выбранной машины:" + freights[x].status);
                            break;
                        }
                    case 3:
                        {
                            freights[x].SendFotRepair();
                            break;
                        }

                    case 4:
                        {
                            freights[x].PickUpFromRepair();
                            break;
                        }
                    case 5:
                        {
                            freights[x].StatusFree();
                            break;
                        }
                    case 6:
                        {
                            Console.WriteLine(freights[x].GetInfo());
                            break;
                        }
                    case 7:
                        {
                            q = -1;
                            break;
                        }
                    default:
                        Console.WriteLine("Такого пунка нет.");
                        break;
                }
            }
        }

    }
}
