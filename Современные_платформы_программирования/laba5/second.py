import pygame
import random
import time
from tkinter import messagebox

# Константы
CELL_SIZE = 40
GRID_SIZE = 15  # Размер лабиринта: 15x15
WIDTH = GRID_SIZE * CELL_SIZE
HEIGHT = GRID_SIZE * CELL_SIZE
WHITE = (255, 255, 255)
BLACK = (0, 0, 0)
BLUE = (0, 0, 255)
RED = (255, 0, 0)
GREEN = (0, 255, 0)
GREY = (220, 220, 220)

# Инициализация pygame
pygame.init()
screen = pygame.display.set_mode((WIDTH, HEIGHT))
pygame.display.set_caption("Лабиринт с подсветкой")
clock = pygame.time.Clock()

# Создание лабиринта с использованием рекурсивного деления
def generate_full_maze(grid_size):
    maze = [[1 for _ in range(grid_size)] for _ in range(grid_size)]

    def carve_passages(x, y):
        directions = [(0, -2), (0, 2), (-2, 0), (2, 0)]
        random.shuffle(directions)

        for dx, dy in directions:
            nx, ny = x + dx, y + dy
            if 0 < nx < grid_size - 1 and 0 < ny < grid_size - 1 and maze[ny][nx] == 1:
                # Убираем стену между текущей клеткой и соседней
                maze[ny][nx] = 0
                maze[y + dy // 2][x + dx // 2] = 0
                carve_passages(nx, ny)

    # Устанавливаем начальную точку и запускаем генерацию
    maze[1][1] = 0
    carve_passages(1, 1)
    return maze

# Создаем лабиринт
maze = generate_full_maze(GRID_SIZE)
start = (1, 1)
end = (GRID_SIZE - 2, GRID_SIZE - 2)
player_pos = list(start)
highlighted_pos = None  # Подсвеченная клетка
invalid_move_pos = None  # Клетка для подсветки красным
invalid_move_time = 0  # Время, когда началась подсветка
moves_count = 0

# Основной игровой цикл
running = True
while running:
    screen.fill(WHITE)

    # Рисование лабиринта
    for row in range(GRID_SIZE):
        for col in range(GRID_SIZE):
            rect = pygame.Rect(col * CELL_SIZE, row * CELL_SIZE, CELL_SIZE, CELL_SIZE)
            if maze[row][col] == 1:
                pygame.draw.rect(screen, BLACK, rect)
            else:
                pygame.draw.rect(screen, WHITE, rect)
            pygame.draw.rect(screen, BLUE, pygame.Rect(start[1] * CELL_SIZE, start[0] * CELL_SIZE, CELL_SIZE, CELL_SIZE))
            pygame.draw.rect(screen, RED, pygame.Rect(end[1] * CELL_SIZE, end[0] * CELL_SIZE, CELL_SIZE, CELL_SIZE))

    # Подсветка клетки
    if highlighted_pos:
        highlight_rect = pygame.Rect(highlighted_pos[1] * CELL_SIZE, highlighted_pos[0] * CELL_SIZE, CELL_SIZE, CELL_SIZE)
        pygame.draw.rect(screen, GREY, highlight_rect)

    # Подсветка клетки красным при неправильном ходе
    if invalid_move_pos:
        if time.time() - invalid_move_time < 1:  # Подсвечивать 1 секунду
            invalid_rect = pygame.Rect(invalid_move_pos[1] * CELL_SIZE, invalid_move_pos[0] * CELL_SIZE, CELL_SIZE, CELL_SIZE)
            pygame.draw.rect(screen, RED, invalid_rect)
        else:
            invalid_move_pos = None  # Убираем подсветку после 1 секунды

    # Рисование игрока
    player_rect = pygame.Rect(player_pos[1] * CELL_SIZE, player_pos[0] * CELL_SIZE, CELL_SIZE, CELL_SIZE)
    pygame.draw.rect(screen, GREEN, player_rect)

    # Обработка событий
    for event in pygame.event.get():
        if event.type == pygame.QUIT:
            running = False
        elif event.type == pygame.KEYDOWN:
            next_pos = list(player_pos)
            if event.key == pygame.K_UP:
                next_pos[0] -= 1
            elif event.key == pygame.K_DOWN:
                next_pos[0] += 1
            elif event.key == pygame.K_LEFT:
                next_pos[1] -= 1
            elif event.key == pygame.K_RIGHT:
                next_pos[1] += 1

            # Проверка на возможность движения
            if 0 <= next_pos[0] < GRID_SIZE and 0 <= next_pos[1] < GRID_SIZE:
                if maze[next_pos[0]][next_pos[1]] == 0:
                    if highlighted_pos == next_pos:
                        # Подтверждение движения
                        player_pos = next_pos
                        moves_count += 1
                        highlighted_pos = None  # Убираем подсветку после перемещения
                    else:
                        # Подсветка клетки
                        highlighted_pos = next_pos
                else:
                    # Подсветка красным при невозможности хода
                    invalid_move_pos = next_pos
                    invalid_move_time = time.time()
                    print("Невозможно двигаться в этом направлении!")
            else:
                print("Выход за пределы лабиринта!")

    # Проверка на завершение игры
    if tuple(player_pos) == end:
        messagebox.showinfo("Победа!", f"Вы дошли до финиша за {moves_count} ходов!")
        running = False

    pygame.display.flip()
    clock.tick(60)

pygame.quit()
