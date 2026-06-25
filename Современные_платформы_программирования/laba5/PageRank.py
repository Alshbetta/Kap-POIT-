import numpy as np

# Определим граф с 4 узлами через матрицу смежности
# Матрица должна быть нормализована так, чтобы сумма элементов в каждом столбце равнялась 1
# Если у узла нет исходящих ссылок, заменяем его равномерным распределением

def create_transition_matrix():
    adjacency_matrix = np.array([
        [0, 1, 1, 0],  # Узел A
        [1, 0, 0, 1],  # Узел B
        [0, 1, 0, 1],  # Узел C
        [1, 0, 1, 0]   # Узел D
    ], dtype=float)

    # Нормализация столбцов (если сумма столбца 0, заменяем на равномерное распределение)
    column_sums = adjacency_matrix.sum(axis=0)
    for i in range(len(column_sums)):
        if column_sums[i] == 0:
            adjacency_matrix[:, i] = 1 / len(adjacency_matrix)
        else:
            adjacency_matrix[:, i] /= column_sums[i]

    return adjacency_matrix

def pagerank(transition_matrix, damping_factor=0.85, epsilon=1e-6, max_iterations=100):
    n = transition_matrix.shape[0]
    rank = np.ones(n) / n  # Начальная вероятность для каждого узла

    # Итерационный процесс
    for iteration in range(max_iterations):
        new_rank = (
            damping_factor * transition_matrix @ rank +  # Основная часть алгоритма
            (1 - damping_factor) / n  # Добавляем равномерное распределение вероятностей ("телепортация")
        )

        # Проверка на сходимость
        if np.linalg.norm(new_rank - rank, ord=1) < epsilon:
            print(f"Сошлось за {iteration + 1} итераций")
            break

        rank = new_rank

    return rank

if __name__ == "__main__":
    # Создаем матрицу переходов
    transition_matrix = create_transition_matrix()

    # Рассчитываем PageRank
    ranks = pagerank(transition_matrix)

    # Вывод результатов
    nodes = ['A', 'B', 'C', 'D']
    print("PageRank для каждого узла:")
    for node, rank in zip(nodes, ranks):
        print(f"{node}: {rank:.4f}")
