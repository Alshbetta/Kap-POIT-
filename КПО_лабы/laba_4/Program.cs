using System;
using System.Collections.Generic;
using System.IO;

namespace laba_4
{
    class Program
    {
        public static bool writeFile(List<string> setwords, string path, bool pr = true)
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
        public struct GeneticData
        {
            public string name;
            public string organism;
            public string formula;
        }

        static List<GeneticData> data = new List<GeneticData>();
        //static int count = 1;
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
        static void ReadSecuences(string FileName)
        {
            StreamReader reader = new StreamReader(FileName);
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                string[] info = line.Split('\t');
                GeneticData protein;
                protein.name = info[0];
                protein.organism = info[1];
                protein.formula = info[2];
                data.Add(protein);
                //count++;
            }
            reader.Close();
        }
        static List<string> ReadCommands(string FileName)
        {
            StreamReader reader = new StreamReader(FileName);
            int counter = 1;
            List<string> genedata = new List<string>();
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                string[] commands = line.Split('\t');
                if (commands[0].Equals("search"))
                {
                    int count = Search(commands[1]).Count;
                    List<int> indexes = Search(commands[1]);
                    genedata.Add($"{counter.ToString("D3")}    {"search"}    {Decoding(commands[1])}");
                    genedata.Add($"{"organism"}    {"protein"}");
                    if (count != 0)
                    {
                        //genedata.Add($"{data[index].organism}    {data[index].name}");
                        for (int i = 0; i < count; ++i)
                        {
                            genedata.Add($"{data[indexes[i]].organism}    {data[indexes[i]].name}");
                        }
                    }
                    else genedata.Add("NOT FOUND");
                    genedata.Add("================================================");
                    counter++;
                }
                if (commands[0].Equals("diff"))
                {
                    genedata.Add($"{counter.ToString("D3")}    {"diff"}    {commands[1]}    {commands[2]}");
                    genedata.Add("amino-acid difference");
                    if (int.TryParse(Diff(commands[1], commands[2]), out var count))
                    {
                        genedata.Add(count.ToString());
                    }
                    else genedata.Add($"MISSING    {Diff(commands[1], commands[2])}");
                    genedata.Add("================================================");
                    counter++;
                }
                if (commands[0].Equals("mode"))
                {
                    genedata.Add($"{counter.ToString("D3")}    {"mode"}    {commands[1]}");
                    genedata.Add("amino-acid occurs");
                    genedata.Add(Mode(commands[1]));
                    genedata.Add("================================================");
                    counter++;
                }

            }
            reader.Close();
            return genedata;
        }
        static List<int> Search(string EnFormula)
        {
            List<int> names = new List<int>();
            string DeFormula = Decoding(EnFormula);
            for (int i = 0; i < data.Count; ++i)
            {
                if (Decoding(data[i].formula).Contains(DeFormula))
                {
                    names.Add(i);
                }
            }
            return names;
        }
        static string Diff(string name1, string name2)
        {
            int difference = 0; string protein1 = String.Empty, protein2 = String.Empty;
            for (int i = 0; i < data.Count; ++i)
            {
                if (data[i].name == name1) protein1 = data[i].formula;
                if (data[i].name == name2) protein2 = data[i].formula;
            }
            if (protein1 != "" && protein2 != "")
            {
                string DeProtein1 = Decoding(protein1);
                string DeProtein2 = Decoding(protein2);
                string smallest = String.Empty;
                if (DeProtein1.Length >= DeProtein2.Length) smallest = DeProtein2;
                else smallest = DeProtein1;
                for (int i = 0; i < smallest.Length; i++)
                {
                    if (DeProtein1[i] != DeProtein2[i]) difference++;
                }
                return (difference + (Math.Abs(DeProtein1.Length - DeProtein2.Length))).ToString();
            }
            if (protein1 == "" && protein2 == "") return $"{name1}    {name2}";
            else if (protein2 == "") return name2;
            else return name1;
        }
        static int Count(string FullString, string PartString)
        {
            int amount = (FullString.Length - FullString.Replace(PartString, "").Length) / PartString.Length;
            return amount;
        }
        static string Mode(string ProteinName)
        {
            string result = String.Empty;
            int index = -1;
            for (int i = 0; i < data.Count; ++i)
            {
                if (data[i].name == ProteinName)
                {
                    index = i;
                    break;
                }
            }
            if (index == -1) return $"MISSING: {ProteinName}";
            else
            {
                int count = Count(data[index].formula, data[index].formula[0].ToString());
                int index_amino = 0;
                for (int i = 1; i < data[index].formula.Length; i++)
                {
                    if (Count(data[index].formula, data[index].formula[i].ToString()) > count)
                    {
                        count = Count(data[index].formula, data[index].formula[i].ToString());
                        index_amino = i;
                    }
                    else if (Count(data[index].formula, data[index].formula[i].ToString()) == count)
                    {
                        if (data[index].formula[index_amino] > data[index].formula[i])
                        {
                            //count = Count(data[index].formula, data[index].formula[i].ToString());
                            index_amino = i;
                        }
                    }
                }
                return $"{data[index].formula[index_amino]}    {count}";
            }
        }
        static string Encoding(string formula)
        {
            string encoded = String.Empty;
            for (int i = 0; i < formula.Length; ++i)
            {
                int count = 1;
                char amino = formula[i];
                while (i < formula.Length - 1 && formula[i + 1] == amino)
                {
                    count++;
                    i++;
                }
                if (count == 1) encoded = encoded + amino;
                if (count == 2) encoded = encoded + amino + amino;
                if (count > 2) encoded = encoded + count + amino;
            }
            return encoded;
        }

        static string Decoding(string formula)
        {
            string decoded = String.Empty;
            for (int i = 0; i < formula.Length; ++i)
            {
                if (char.IsDigit(formula[i]))
                {
                    char amino = formula[i + 1];
                    int count = formula[i] - '0';
                    for (int j = 0; j < count - 1; j++)
                    {
                        decoded = decoded + amino;
                    }
                }
                else decoded = decoded + formula[i];
            }
            return decoded;
        }

        static bool IsValid(string formula)
        {
            List<char> letters = new List<char>() { 'A', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'K', 'L', 'M', 'N', 'P', 'Q', 'R', 'S', 'T', 'V', 'W', 'Y' };
            foreach (char amino in formula)
            {
                if (!letters.Contains(amino)) return false;
            }
            return true;
        }


        static void Main(string[] args)
        {
            createFile("genedata.0.txt");
            ReadSecuences("secuences.0.txt");
            ReadCommands("commands.0.txt");
            writeFile(ReadCommands("commands.0.txt"), "genedata.0.txt");
        }
    }
}