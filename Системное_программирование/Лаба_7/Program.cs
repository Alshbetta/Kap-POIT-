// See https://aka.ms/new-console-template for more information
using VectorLib;


MainFunction();
while (true)
{
    Console.WriteLine("1.Продолжить;\n2.Выход.");
    string line = Console.ReadLine().Trim();
    if (Int32.TryParse(line, out int x))
    {
        if (x == 1) MainFunction();
        else break;
    }
    else Console.WriteLine("Введены некорректные данные.");
}

void  MainFunction()
{
    Console.WriteLine("Введите координаты вектора а через пробел: ");
    Vector a;
    while (true)
    {
        string? line = Console.ReadLine();
        string[] coordinates = line.Trim().Split(' ');
        if (double.TryParse(coordinates[0], out double x))
        {
            if (double.TryParse(coordinates[1], out double y))
            {
                if (double.TryParse(coordinates[2], out double z))
                {
                    a = new Vector(x, y, z);
                    break;
                }
                else Console.WriteLine("Введены некорректные данные. Попробуйте еще раз: ");
            }
            else Console.WriteLine("Введены некорректные данные. Попробуйте еще раз: ");
        }
        else Console.WriteLine("Введены некорректные данные. Попробуйте еще раз: ");
    }
    Console.WriteLine("Введите координаты вектора b через пробел: ");
    Vector b;
    while (true)
    {
        string? line = Console.ReadLine();
        string[] coordinates = line.Trim().Split(' ');
        if (double.TryParse(coordinates[0], out double x))
        {
            if (double.TryParse(coordinates[1], out double y))
            {
                if (double.TryParse(coordinates[2], out double z))
                {
                    b = new Vector(x, y, z);
                    break;
                }
                else Console.WriteLine("Введены некорректные данные. Попробуйте еще раз: ");
            }
            else Console.WriteLine("Введены некорректные данные. Попробуйте еще раз: ");
        }
        else Console.WriteLine("Введены некорректные данные. Попробуйте еще раз: ");
    }
    Vector c = a.Product(b);
    Console.WriteLine($"Векторное произведение векторов а и b равно вектору с с координатами: {c.x}, {c.y}, {c.z}");
}
