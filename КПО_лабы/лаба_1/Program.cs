using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба_1
{
    class Program
    {
        static bool checkElements(string[] numberparts)
        {
            if (numberparts.Length != 2) return false;
            else return true;
        }

        static bool checkNumber(string numberparts)
        {
            int number = 0;
            return int.TryParse(numberparts, out number) && number >= 0 && numberparts.Length == 4;
        }

        static bool checkString(string numberparts)
        {
            if (numberparts.Length != 3) return false;
            for (int i = 0; i < numberparts.Length; i++)
            {
                if (!(numberparts[i] >= 'A' && numberparts[i] <= 'Z')) return false;
            }
            return true;
        }

        static string letterReplace(string letters)
        {
            for (int i = 2; i >= 0; i--)
            {
                if (letters[i] != 'Z')
                {
                    letters = letters.Remove(i, 1).Insert(i, ((char)(letters[i] + 1)).ToString());
                    break;
                }
                else
                {
                    letters = letters.Remove(i, 1).Insert(i, "A");
                }
            }
            return letters;
        }
        static string numbersReplace(string number, string[] numberparts)
        {
            if (number == "ZZZ 9999") Console.WriteLine("Last one");
            else
            {
                int nums;
                string letters = numberparts[0];
                int.TryParse(numberparts[1], out nums);

                if (nums == 9999)
                {
                    letters = letterReplace(numberparts[0]);
                    nums = 0;
                }
                else
                {
                    nums++;
                }
                number = $"{letters} {string.Format("{0:d4}", nums)} ";
            }
            return number;
        }


        static void Main(string[] args)
        {
            Console.WriteLine("Введите номерной знак: ");
            string number = Console.ReadLine().Trim();
            string[] numberparts = number.Split(' ');
            if (checkElements(numberparts) && checkNumber(numberparts[1]) && checkString(numberparts[0]))
            {
                Console.WriteLine(numbersReplace(number, numberparts));
            }
            else
            {
                Console.WriteLine("Некорректный ввод");
            }

        }
    }



}





