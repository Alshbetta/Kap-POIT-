import numpy as np
from sklearn.decomposition import PCA
import matplotlib.pyplot as plt

# Данные: рост и вес
X = np.array([
    [160, 55],
    [165, 60],
    [170, 65],
    [175, 70],
    [180, 75],
    [185, 80]
])

# Применяем PCA, оставляем 1 компоненту
pca = PCA(n_components=1)
X_pca = pca.fit_transform(X)  # Данные в координатах главной компоненты
X_reconstructed = pca.inverse_transform(X_pca)  # Восстановленные данные

# Визуализация
plt.figure(figsize=(8, 6))
plt.scatter(X[:, 0], X[:, 1], color='blue', label="Исходные данные")  # Исходные точки
plt.scatter(X_reconstructed[:, 0], X_reconstructed[:, 1], color='orange', label="Проекция на главную компоненту")  # Проекция
for i in range(len(X)):
    plt.plot([X[i, 0], X_reconstructed[i, 0]], [X[i, 1], X_reconstructed[i, 1]], 'gray', linestyle='--')  # Линии проекции

# Добавляем главную компоненту
vector = pca.components_[0]  # Направление главной компоненты
origin = X.mean(axis=0)  # Центр данных
plt.quiver(*origin, *vector * 20, color='red', scale=1, scale_units='xy', angles='xy', label='Главная компонента')

plt.xlabel("Рост (см)")
plt.ylabel("Вес (кг)")
plt.title("PCA: Проекция данных на главную компоненту")
plt.legend()
plt.grid()
plt.show()
