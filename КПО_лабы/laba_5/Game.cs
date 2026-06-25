using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace laba_5
{
    
    class Game
    {
        public int size;
        public Player cat;
        public Player mouse;
        public Game(int size)
        {
            this.size = size;
            cat = new Player("Cat");
            mouse = new Player("Mouse");
        }

        public void Run()
        {

            StreamWriter WriteFile = new StreamWriter("D:\\КПО_лабы\\laba_5\\PursuitLog.txt", false);
            string PathOfFileToRead = "D:\\КПО_лабы\\laba_5\\ChaseData.txt";
            string[] ReadFile = File.ReadAllLines(PathOfFileToRead);
            WriteFile.WriteLine("Cat and Mouse" + "\n");
            WriteFile.WriteLine("Cat " + "Mouse  " + "Distance");
            WriteFile.WriteLine("-------------------");


            string Vopros = "??";
            int quit = 0;
            for (int i = 1; i < ReadFile.Length; i++)
            {
                string[] PartsOfLine = ReadFile[i].Trim().Split(" ", 2, System.StringSplitOptions.None);
                switch (PartsOfLine[0])
                {
                    case "M":
                        mouse.Move(int.Parse(PartsOfLine[1]), size);
                        if (cat.position == mouse.position)
                        {
                            quit = -1;
                            WriteFile.WriteLine("-------------------");
                            WriteFile.WriteLine("Distance traveled:   Mouse     Cat");
                            WriteFile.WriteLine(mouse.distance.ToString().PadLeft(26, ' ') + cat.distance.ToString().PadLeft(8, ' ') + "\n");
                            WriteFile.WriteLine("Mouse caught at: " + mouse.position);
                            break;
                        }
                        break;
                    case "C":
                        cat.Move(int.Parse(PartsOfLine[1]), size);
                        if (cat.position == mouse.position)
                        {
                            quit = -1;
                            WriteFile.WriteLine("-------------------");
                            WriteFile.WriteLine("Distance traveled:   Mouse     Cat");
                            WriteFile.WriteLine(mouse.distance.ToString().PadLeft(26, ' ') + cat.distance.ToString().PadLeft(8, ' ') + "\n");
                            WriteFile.WriteLine("Mouse caught at: " + mouse.position);
                            break;
                        }
                        break;
                    case "P":
                        if (cat.position == mouse.position && mouse.position != 0)
                        {
                            quit = -1;
                            WriteFile.WriteLine("-------------------");
                            WriteFile.WriteLine("Distance traveled:   Mouse     Cat");
                            WriteFile.WriteLine(mouse.distance.ToString().PadLeft(26, ' ') + cat.distance.ToString().PadLeft(8, ' ') + "\n");
                            WriteFile.WriteLine("Mouse caught at: " + mouse.position);
                            break;
                        }
                        else
                        {
                            if (cat.position == 0)
                            {
                                WriteFile.Write(Vopros.PadLeft(3, ' '));
                            }
                            else WriteFile.Write(cat.position.ToString().PadLeft(3, ' '));
                            if (mouse.position == 0)
                            {
                                WriteFile.Write(Vopros.PadLeft(6, ' '));
                            }
                            else WriteFile.Write(mouse.position.ToString().PadLeft(6, ' '));
                            if (mouse.position != 0 && cat.position != 0)
                            {
                                WriteFile.WriteLine((Math.Abs(mouse.position - cat.position)).ToString().PadLeft(10, ' '));
                            }
                            else WriteFile.WriteLine(" ");

                        }
                        break;


                }

                if (quit == -1) break;

            }
            if (quit == 0)
            {
                WriteFile.WriteLine("-------------------");
                WriteFile.WriteLine("Distance traveled:   Mouse     Cat");
                WriteFile.WriteLine(mouse.distance.ToString().PadLeft(26, ' ') + cat.distance.ToString().PadLeft(8, ' ') + "\n");
                WriteFile.WriteLine("Mouse evaded Cat");
            }
            WriteFile.Close();
        }


    }
}
