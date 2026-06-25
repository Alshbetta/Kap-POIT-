print('Введите x1 первой клетки')
x1 = int(input())
print('Введите y1 первой клетки')
y1 = int(input())
print('Введите x2 второй клетки')
x2 = int(input())
print('Введите y2 второй клетки')
y2 = int(input())
z = x1 + y1
p = x2 + y2
k = z % 2
f = p % 2
if k == f == 0:
    print('Yes, white')
if k == f != 0:
    print('Yes, black')
if k != f:
    print('No')

