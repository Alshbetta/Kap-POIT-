using System;
using System.IO;
using System.Text;
using System.Linq;


StringBuilder text = new StringBuilder(String.Empty, 300);
StringBuilder text1 = new StringBuilder(300);

string pathOut = @"C:\Users\Сашка\OneDrive\Desktop\3.unScrambled.txt";
string pathIn = @"C:\Users\Сашка\OneDrive\Desktop\3.Scrambled.txt";
File.Create(pathOut).Close();
StreamReader sr = new StreamReader(pathIn);
string line = " ";

string secondLine = File.ReadLines(pathIn).Skip(1).First();
string[] shifr = secondLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
for (int i = 0; i < shifr.Length; i++)
{
    Console.WriteLine($"{i} { shifr[i]} ");
}

while (true)
{
    line = sr.ReadLine();
    if (line.StartsWith("// Text:"))
    {
        line = sr.ReadLine();
        do
        {
            text.Append(line);
            text.Append('\n');
            line = sr.ReadLine();
        } while (line != null);
        break;
    }
}

Console.WriteLine($"Length of text - {text.Length}");
text1.Insert(0, " ", text.Length - 1);

int q = text.Length / 20;
Console.WriteLine($"Num of symbols / 20 - {q}");
int[] shifr2 = new int[text.Length - (q * 20 + 1)];
for (int i = 0; i < shifr2.Length; i++)
{
    shifr2[i] = 21;
}
int c;
for (int i = 0; i < q + 1; i++)
{
    if (i == q)
    {
        for (int b = 0; b < text.Length - (i * 20 + 1); b++)
        {

            c = b;
            while (shifr2[b] > text.Length - (q * 20 + 2))
            {
                shifr2[b] = Convert.ToInt32(shifr[c]);
                c = Convert.ToInt32(shifr[c]);
            };
            text1[i * 20 + b] = text[i * 20 + shifr2[b]];

        }
        break;
    }
    for (int j = 0; j < 20; j++)
    {

        text1[i * 20 + j] = text[i * 20 + Convert.ToInt32(shifr[j])];

    }
}
Console.WriteLine($"{text}\n");
Console.WriteLine($"{text1}");

int k = 0;
while (k != 20)
{
    await File.AppendAllTextAsync(pathOut, $"{k} ");
    k++;
}
await File.AppendAllTextAsync(pathOut, $"\n");
k = 0;
while (k != 20)
{
    await File.AppendAllTextAsync(pathOut, $"{shifr[k]} ");
    k++;
}
await File.AppendAllTextAsync(pathOut, $"\n");
await File.AppendAllTextAsync(pathOut, $"---------------------------------------------------\n");
await File.AppendAllTextAsync(pathOut, $"{text1}");

sr.Close();