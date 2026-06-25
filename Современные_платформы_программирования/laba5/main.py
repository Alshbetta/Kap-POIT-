import pygame
import random
from collections import deque

# Инициализация Pygame
pygame.init()

# Размеры экрана и ячеек лабиринта
WIDTH, HEIGHT = 600, 600
CELL_SIZE = 30
GRID_WIDTH = WIDTH // CELL_SIZE
GRID_HEIGHT = HEIGHT // CELL_SIZE

# Цвета
WHITE = (255, 255, 255)
BLACK = (0, 0, 0)
GREEN = (0, 255, 0)  # Старт
RED = (255, 0, 0)  # Финиш
YELLOW = (255, 255, 0)  # Игрок

# Устанавливаем размер окна
screen = pygame.display.set_mode((WIDTH, HEIGHT))
pygame.display.set_caption("Лабиринт")

# Класс для создания проходимого лабиринта
class Maze:
    def __init__(self):
        # Создаем пустой лабиринт с границами
        self.grid = [[1 for _ in range(GRID_WIDTH)] for _ in range(GRID_HEIGHT)]
        self.start = (0, 0)
        self.end = (GRID_WIDTH - 1, GRID_HEIGHT - 1)

        # Генерация лабиринта с гарантированной проходимостью
        self.generate_maze_iterative(self.start[0], self.start[1])

        # Проверяем, что путь от старта до финиша существует
        while not self.is_path(self.start, self.end):
            self.__init__()

        self.grid[self.start[1]][self.start[0]] = 2  # Старт
        self.grid[self.end[1]][self.end[0]] = 3  # Финиш

    def generate_maze_iterative(self, x, y):
        # Итеративный алгоритм вместо рекурсивного
        stack = [(x, y)]
        self.grid[y][x] = 0

        directions = [(0, 1), (1, 0), (0, -1), (-1, 0)]
        while stack:
            cx, cy = stack[-1]
            random.shuffle(directions)
            for dx, dy in directions:
                nx, ny = cx + dx * 2, cy + dy * 2
                if 0 <= nx < GRID_WIDTH and 0 <= ny < GRID_HEIGHT and self.grid[ny][nx] == 1:
                    self.grid[cy + dy][cx + dx] = 0  # Очищаем стену между клетками
                    self.grid[ny][nx] = 0  # Очищаем следующую клетку
                    stack.append((nx, ny))
                    break
            else:
                stack.pop()

    def draw(self):
        for y in range(GRID_HEIGHT):
            for x in range(GRID_WIDTH):
                rect = pygame.Rect(x * CELL_SIZE, y * CELL_SIZE, CELL_SIZE, CELL_SIZE)
                if self.grid[y][x] == 1:  # Стена
                    pygame.draw.rect(screen, BLACK, rect)
                elif self.grid[y][x] == 2:  # Старт
                    pygame.draw.rect(screen, GREEN, rect)
                elif self.grid[y][x] == 3:  # Финиш
                    pygame.draw.rect(screen, RED, rect)
                else:  # Путь
                    pygame.draw.rect(screen, WHITE, rect, 1)

    def is_path(self, start, end):
        # Проверка пути с помощью BFS
        queue = deque([start])
        visited = [[False for _ in range(GRID_WIDTH)] for _ in range(GRID_HEIGHT)]
        visited[start[1]][start[0]] = True

        directions = [(0, 1), (1, 0), (0, -1), (-1, 0)]
        while queue:
            x, y = queue.popleft()
            if (x, y) == end:
                return True
            for dx, dy in directions:
                nx, ny = x + dx, y + dy
                if 0 <= nx < GRID_WIDTH and 0 <= ny < GRID_HEIGHT:
                    if not visited[ny][nx] and self.grid[ny][nx] != 1:
                        visited[ny][nx] = True
                        queue.append((nx, ny))
        return False

# Класс для управления игроком
class Player:
    def __init__(self):
        self.x, self.y = 0, 0
        self.moves = 0

    def move(self, dx, dy, maze):
        new_x, new_y = self.x + dx, self.y + dy
        if 0 <= new_x < GRID_WIDTH and 0 <= new_y < GRID_HEIGHT:
            if maze.grid[new_y][new_x] != 1:  # Если не стена
                self.x, self.y = new_x, new_y
                self.moves += 1
                if maze.grid[new_y][new_x] == 3:  # Если достигли финиша
                    print(f"Поздравляем! Вы прошли лабиринт за {self.moves} ходов.")
                    return 'finish'
                return True
        print("Нельзя идти в этом направлении!")
        return False

    def draw(self):
        rect = pygame.Rect(self.x * CELL_SIZE, self.y * CELL_SIZE, CELL_SIZE, CELL_SIZE)
        pygame.draw.rect(screen, YELLOW, rect)

# Основной игровой цикл
def main():
    maze = Maze()
    player = Player()
    clock = pygame.time.Clock()
    running = True

    while running:
        screen.fill(WHITE)

        # Отображаем лабиринт и игрока
        maze.draw()
        player.draw()

        # Обработка событий
        for event in pygame.event.get():
            if event.type == pygame.QUIT:
                running = False

        keys = pygame.key.get_pressed()

        # Движение игрока
        if keys[pygame.K_LEFT]:
            if player.move(-1, 0, maze) == 'finish':
                running = False
        if keys[pygame.K_RIGHT]:
            if player.move(1, 0, maze) == 'finish':
                running = False
        if keys[pygame.K_UP]:
            if player.move(0, -1, maze) == 'finish':
                running = False
        if keys[pygame.K_DOWN]:
            if player.move(0, 1, maze) == 'finish':
                running = False

        pygame.display.flip()
        clock.tick(10)

# Запуск игры
if __name__ == "__main__":
    main()
    pygame.quit()
