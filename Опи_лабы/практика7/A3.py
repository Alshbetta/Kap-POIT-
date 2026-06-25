
import random

sum = 0
n = random.randint(333, 1597)
k = n
print(n)
f = open('numbers', 'w')
f.close()
while n > 0:
    file = open('numbers', 'a')
    number = random.randint(0, 9)
    file.write(str(number))
    file.write('\n')
    file.close
    n = n - 1
    sum = sum + number

ile = open('numbers')
for s in ile:
    print(s)
print("Среднее арифмитическое всех чисел = ", sum/k)

