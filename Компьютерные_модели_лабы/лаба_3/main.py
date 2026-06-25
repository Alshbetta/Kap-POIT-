import numpy as np
import matplotlib.pyplot as plt
from scipy import interpolate

x = np.array([-11, -8, -5, -2, 1, 4, 5, 8, 9, 11])
y = np.array([182.5, 81.23, 44.23, 16.47, 9.4, 4.14, 1.47, 0.28, -0.12, -0.35])
f1 = interpolate.interp1d(x, y, kind='linear')
f2 = interpolate.interp1d(x, y, kind='quadratic')
f3 = interpolate.interp1d(x, y, kind='cubic')
x1 = np.linspace(-11, 11, 270)
plt.plot(x, y, "o", x1, f1(x1), '-')
plt.grid()
plt.show()
plt.plot(x, y, "o", x1, f2(x1), '-')
plt.grid()
plt.show()
plt.plot(x, y, "o", x1, f3(x1), '-')
plt.grid()
plt.show()
