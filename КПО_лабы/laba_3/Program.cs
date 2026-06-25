using System;
using System.Collections.Generic;
using System.IO;

namespace laba_3
{
    class Program
    {

        public static List<string> readFile(string path)
        {
            List<string> text = new List<string>();
            StreamReader reader = new StreamReader(path);
            string str;
            while ((str = reader.ReadLine()) != null)
            {
                if ((str.Length != 0 && !str.StartsWith("//")))
                {
                    text.Add(str);
                }
            }
            reader.Close();
            return text;
        }

        public static bool createFile(string name)
        {
            try
            {
                string patch = Directory.GetCurrentDirectory() + '\\' + name;
                FileStream fstream = new FileStream(patch, FileMode.OpenOrCreate);
                File.SetAttributes(patch, FileAttributes.Normal);
                fstream.Close();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public static bool writeFile_1(List<string> setwords, string path, bool pr = true)
        {
            try
            {
                if (setwords.Count == 0)
                {
                    return true;
                }
                StreamWriter write = new StreamWriter(path, pr);

                foreach (string value in setwords)
                {
                    write.WriteLine(value);
                }
                write.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        static List<int> PermutationFromStringToListInt(string text)
        {
            List<int> PermutationInt = new List<int>();
            string[] PermutationString = text.Split(' ');
            foreach (string value in PermutationString)
            {
                if (int.TryParse(value, out var number))
                {
                    PermutationInt.Add(number);
                }
            }
            return PermutationInt;
        }

        static List<char> CreateLetters(List<string> text)
        {
            List<char> letters = new List<char>();
            for (int i = 0; i < text.Count; ++i)
            {
                foreach (char letter in text[i])
                {
                    letters.Add(letter);
                }
                if (i != text.Count - 1) letters.Add('\n');
            }
            return letters;
        }

        static List<char> Begin(List<char> letters, List<int> Permutation, int size)
        {
            List<char> End = new List<char>();
            int plus = 0;
            for (int i = 0; i < (size / 20) * 20; i += 20)
            {
                for (int j = 0; j < 20; j++)
                {
                    End.Add(letters[Permutation[j] + plus]);
                }
                plus += 20;
            }
            return End;
        }
        static List<char> Finish(List<char> letters, List<int> Permutation, int size)
        {
            List<char> End = new List<char>();
            for (int j = 0; j < (size - (size / 20) * 20); ++j)
            {
                while (Permutation[j] >= (size - (size / 20) * 20))
                {
                    Permutation[j] = Permutation[Permutation[j]];
                }
                End.Add(letters[((size / 20) * 20) + Permutation[j]]);
            }
            return End;
        }
        static List<char> result(List<string> text)
        {
            List<int> Permutation = PermutationFromStringToListInt(text[0]);
            int.TryParse(text[1], out var size);
            text.RemoveRange(0, 2);
            List<char> letters = CreateLetters(text);
            List<char> End = new List<char>();
            if (letters.Count >= 20)
            {
                End = Begin(letters, Permutation, size);
                End.AddRange(Finish(letters, Permutation, size));
                return End;
            }
            else
            {
                End = Finish(letters, Permutation, size);
                return End;
            }
        }

        static string NewPerm(List<int> OldPerm)
        {
            List<int> NewPermutation = new List<int>();
            for (int i = 0; i < 20; ++i)
            {
                NewPermutation.Add(0);
            }
            for (int i = 0; i < 20; ++i)
            {
                NewPermutation[OldPerm[i]] = i;
            }
            string perm = "         ";
            for (int i = 0; i < 20; ++i)
            {
                perm += NewPermutation[i] + " ";
            }
            return perm;
        }

        static string words(List<char> letters)
        {
            string lines = "";
            foreach (char symbol in letters)
            {
                lines += symbol;
            }
            return lines;
        }
        static void Main(string[] args)
        {
            createFile("text0.txt");
            List<string> text = readFile("text2.txt");
            string a = NewPerm(PermutationFromStringToListInt(text[0]));
            int.TryParse(text[1], out var size);
            List<string> Mass = new List<string>();
            Mass.Add("++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            Mass.Add($"Decrypting {size} characters");
            Mass.Add("Using:   0 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19");
            Mass.Add(a);
            Mass.Add(words(result(text)));
            Mass.Add("++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            writeFile_1(Mass, "Text0.txt");
        }
    }
}