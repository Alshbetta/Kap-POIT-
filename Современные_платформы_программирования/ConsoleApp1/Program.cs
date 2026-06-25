using System;
using System.Collections.Generic;

namespace ConsoleMazeGame
{
    class Program
    {
        static int[,] maze;
        static int width = 21; // Ширина лабиринта (нечетное число для корректной генерации)
        static int height = 21; // Высота лабиринта (нечетное число для корректной генерации)

        static int playerX = 1, playerY = 1; // Начальная позиция игрока
        static int finishX, finishY;         // Позиция финиша
        static int steps = 0;                // Количество шагов

        static void Main()
        {
            Console.CursorVisible = false;

            GenerateMaze();
            finishX = width - 2; // Устанавливаем финиш в правом нижнем углу
            finishY = height - 2;

            while (true)
            {
                Console.Clear();
                DrawMaze();

                if (playerX == finishX && playerY == finishY)
                {
                    Console.SetCursorPosition(0, height + 1);
                    Console.WriteLine($"Поздравляем, вы дошли до финиша! Количество шагов: {steps}");
                    Console.WriteLine("Нажмите любую клавишу, чтобы выйти...");
                    Console.ReadKey();
                    break;
                }

                ConsoleKey key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        MovePlayer(0, -1);
                        break;
                    case ConsoleKey.DownArrow:
                        MovePlayer(0, 1);
                        break;
                    case ConsoleKey.LeftArrow:
                        MovePlayer(-1, 0);
                        break;
                    case ConsoleKey.RightArrow:
                        MovePlayer(1, 0);
                        break;
                }
            }
        }

        static void GenerateMaze()
        {
            maze = new int[height, width];

            // Заполняем лабиринт стенами
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    maze[y, x] = 1;

            // Стартуем с начальной точки
            RecursiveMazeGeneration(1, 1);
        }

        static void RecursiveMazeGeneration(int x, int y)
        {
            maze[y, x] = 0; // Открываем текущую клетку
            var directions = new List<(int dx, int dy)> { (0, -2), (0, 2), (-2, 0), (2, 0) };
            var random = new Random();
            directions.Sort((a, b) => random.Next(-1, 2)); // Перемешиваем направления случайным образом

            foreach (var (dx, dy) in directions)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (nx > 0 && ny > 0 && nx < width - 1 && ny < height - 1 && maze[ny, nx] == 1)
                {
                    maze[y + dy / 2, x + dx / 2] = 0; // Открываем стену между клетками
                    RecursiveMazeGeneration(nx, ny);
                }
            }
        }

        static void DrawMaze()
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (x == playerX && y == playerY)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write("P"); // Игрок
                    }
                    else if (x == finishX && y == finishY)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("F"); // Финиш
                    }
                    else if (maze[y, x] == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("#"); // Стена
                    }
                    else
                    {
                        Console.Write(" "); // Свободное пространство
                    }
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }

        static void MovePlayer(int dx, int dy)
        {
            int newX = playerX + dx;
            int newY = playerY + dy;

            if (newX < 0 || newY < 0 || newX >= width || newY >= height || maze[newY, newX] == 1)
            {
                Console.SetCursorPosition(0, height + 1);
                Console.WriteLine("Движение невозможно!");
                return;
            }

            playerX = newX;
            playerY = newY;
            steps++;
        }
    }
}
