using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba_1._1
{
    class Program
    {
        static bool LengthOfNumber(string[] parts)
        {
            if (parts.Length != 2) return false;
            else return true;
        }

        static bool CheckLengthLetters(string letters)
        {
            if (letters.Length != 3) return false;
            for (int i = 0; i < letters.Length; i++)
            {
                if (!(letters[i] >= 'A' && letters[i] <= 'Z')) return false;
            }
            return true;
        }


        static bool CheckLengthNumbers(string numbers)
        {
            int number = 0;
            return int.TryParse(numbers, out number) && number >= 0 && numbers.Length == 4 && (!(numbers.Contains("+"))) && (!(numbers.Contains("-")));
        }

        static string ChangeLetters(string letters)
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

        static string ChangeNumbers(string number, string[] numberparts)
        {
            if (number == "ZZZ 9999") Console.WriteLine("Последний номерной знак");
            else
            {
                int nums;
                string letters = numberparts[0];
                int.TryParse(numberparts[1], out nums);

                if (nums == 9999)
                {
                    letters = ChangeLetters(numberparts[0]);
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
            Console.WriteLine("Введите номерной знак ");
            string Number = Console.ReadLine();
            string[] PartsOfNumber = Number.Trim().Split(' ');
            if (LengthOfNumber(PartsOfNumber) && CheckLengthLetters(PartsOfNumber[0]) && CheckLengthNumbers(PartsOfNumber[1]))
            {
                Console.WriteLine(ChangeNumbers(Number, PartsOfNumber));
            }
            else
            {
                Console.WriteLine("Введён некоректный номерной знак");
            }
        }
    }
}
