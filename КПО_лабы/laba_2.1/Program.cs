using System;
using System.IO;


namespace laba_2._1
{
    class Program
    {
        static (int Distance, int Position) Move(int Step, int Field, int Position, int Distance)
        {

            if (Position != 0) Distance = Distance + Math.Abs(Step);
            else Distance = 0;
            do
            {
                
                if (Position + Step == 0 && Distance != 0) Position = Field;
                else if (Position + Step < 0) Position = Field + (Position + Step);
                else if (Position + Step > Field) Position = Math.Abs(Field - (Position + Step));
                else Position = Position + Step;
            } while (Position < 0 || Position > Field);
            


            return (Distance, Position);

        }

        
        static void Main(string[] args)
        {
            StreamWriter WriteFile = new StreamWriter("D:\\КПО_лабы\\laba_2.1\\PursuitLog.txt", false);
            string PathOfFileToRead = "D:\\КПО_лабы\\laba_2.1\\ChaseData.txt";
            string[] ReadFile = File.ReadAllLines(PathOfFileToRead);
            WriteFile.WriteLine("Cat and Mouse" + "\n");
            WriteFile.WriteLine("Cat " + "Mouse  " + "Distance");
            WriteFile.WriteLine("-------------------");

            int N = Convert.ToInt32(ReadFile[0].Trim());
            int MousePosition = 0;
            int MouseDistance = 0;
            int CatDistance = 0;
            int CatPosition = 0;
            string Vopros = "??";
            int quit = 0;
            for (int i = 1; i < ReadFile.Length; i++)
            {
                string[] PartsOfLine = ReadFile[i].Trim().Split(" ", 2, System.StringSplitOptions.None);
                switch(PartsOfLine[0])
                {
                    case "M":
                        ( MouseDistance, MousePosition ) = Move(int.Parse(PartsOfLine[1]), N, MousePosition, MouseDistance);
                        if (CatPosition == MousePosition)
                        {
                            quit = -1;
                            WriteFile.WriteLine("-------------------");
                            WriteFile.WriteLine("Distance traveled:   Mouse     Cat");
                            WriteFile.WriteLine(MouseDistance.ToString().PadLeft(26, ' ') + CatDistance.ToString().PadLeft(8, ' ') + "\n");
                            WriteFile.WriteLine("Mouse caught at: " + MousePosition);
                            break;
                        }
                        break;
                    case "C":
                        ( CatDistance, CatPosition) = Move(int.Parse(PartsOfLine[1]), N, CatPosition, CatDistance);
                        if (CatPosition == MousePosition)
                        {
                            quit = -1;
                            WriteFile.WriteLine("-------------------");
                            WriteFile.WriteLine("Distance traveled:   Mouse     Cat");
                            WriteFile.WriteLine(MouseDistance.ToString().PadLeft(26, ' ') + CatDistance.ToString().PadLeft(8, ' ') + "\n");
                            WriteFile.WriteLine("Mouse caught at: " + MousePosition);
                            break;
                        }
                        break;
                    case "P":
                        if (CatPosition == MousePosition)
                        {
                            quit = -1;
                            WriteFile.WriteLine("-------------------");
                            WriteFile.WriteLine("Distance traveled:   Mouse     Cat");
                            WriteFile.WriteLine(MouseDistance.ToString().PadLeft(26, ' ') + CatDistance.ToString().PadLeft(8, ' ') + "\n");
                            WriteFile.WriteLine("Mouse caught at: " + MousePosition);
                            break;
                        }
                        else
                        {
                            if (CatPosition == 0)
                            {
                                WriteFile.Write(Vopros.PadLeft(3, ' '));
                            }
                            else WriteFile.Write(CatPosition.ToString().PadLeft(3, ' '));
                            if (MousePosition == 0)
                            {
                                WriteFile.Write(Vopros.PadLeft(6, ' '));
                            }
                            else WriteFile.Write(MousePosition.ToString().PadLeft(6, ' '));
                            if (MousePosition != 0 && CatPosition != 0)
                            {
                                WriteFile.WriteLine((Math.Abs(MousePosition - CatPosition)).ToString().PadLeft(10, ' '));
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
                WriteFile.WriteLine(MouseDistance.ToString().PadLeft(26, ' ') + CatDistance.ToString().PadLeft(8, ' ') + "\n");
                WriteFile.WriteLine("Mouse evaded Cat");
            }
            WriteFile.Close();
        }
    }
}
