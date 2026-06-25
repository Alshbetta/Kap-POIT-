import numpy as np
from scipy.optimize import curve_fit
import matplotlib.pyplot as plt

x = np.array([1.0, 1.6, 2.2, 2.8, 3.4, 4.0, 4.6, 5.2, 5.8, 6.4])
y = np.array([5.7, 4.8, 3.9, 3.7, 3.8, 2.1, 1.9, 1.6, 1.2, 2.4])

def model1(x, a, b):
    y=a * x + b
    return y

def model2(x,a,b,c):
    y=a*x**2+b*c+c
    return y

def model3(x,a,b,c,d):
    y=a*x**3+b*x**2+c*x+d
    return y

def model4(x,a,b,c,d,e):
    y=a*x**4+b*x**3+c*x**3+d*x+e
    return y

def model5(t,a,b,c,d,e,f):
    y=a*t**5+b*t**4+c*t**3+d*t**2+e*t+f
    return y


popt, pcov = curve_fit(model1, x, y)
print(popt)
plt.plot(x, y, 'or')

xmodel=np.arange(-1, 6.5, 0.1)

ymodel=model1(xmodel,*popt)
#ymodel=model2(xmodel,*popt)
#ymodel=model3(xmodel,*popt)
#ymodel=model4(xmodel,*popt)
#ymodel=model5(xmodel,*popt)

plt.plot(xmodel, ymodel,'b')
plt.grid()
plt.show()