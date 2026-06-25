1
name = input()
print('Hello, ', name, '!', sep='')
2
n = int(input())

p1 = '   _~_    '
p2 = '  (o o)   '
p3 = ' /  V  \  '
p4 = '/(  _  )\ '
p5 = '  ^^ ^^   '

print(p1 * n)
print(p2 * n)
print(p3 * n)
print(p4 * n)
print(p5 * n)
3 #делёж яблок1
students = int(input())
apples = int(input())

apples_part = apples // students
print(apples_part)
4#делёж яблок2

students = int(input())
apples = int(input())

apples_left = apples % students
print(apples_left)
5#Степень двойки
print(2 ** int(input()))
6#Последняя цифра
print(int(input()) % 10)
7#Первая цифра двузначного числа
print(int(input()) // 10)
8# Сумма цифр трехзначного числа
n = int(input())
dig1 = n % 10
dig2 = (n % 100 - n % 10) // 10
dig3 = (n % 1000 - n % 100) // 100
print(dig1 + dig2 + dig3)
9#100A
print('A' * 100)
10#Электронные часы-1
n = int(input())
days = n // 1440
hours = n // 60 - days * 24
minutes = n - hours * 60 - days * 1440

print(hours, minutes)
11#Стоимость покупки
rub_per_cake = int(input())
kop_per_cake = int(input())
cakes = int(input())

cakes_cost_kop = (rub_per_cake * 100 + kop_per_cake) * cakes
total_rub = cakes_cost_kop // 100
total_kop = cakes_cost_kop % 100

print(total_rub, total_kop)
12#Следующее и предыдущее
num = int(input())
print('The next number for the number ', num, ' is ', num + 1, '.', sep='')
print('The previous number for the number ', num, ' is ', num - 1, '.', sep='')
1#
n = int(input())
print(n // 10 - n // 100 * 10)
2#0 в 1 и наоборот
xor_ = int(input()) ^ 1
print(xor_)
3#Следующее четное
n = int(input())
next_even = (n + 2) // 2 * 2
print(next_even)
4#100 раз подряд в квадрате
n_str = input()
print((int(n_str * 100)) ** 2)
5#МКАД
v = int(input())
t = int(input())

print((v * t) % 109)
6#Электронные часы-2
n = int(input())
n -= n // 86400 * 86400  # исключим количество дней

h = n // 3600
mm = (n - h * 3600) // 60
ss = n - mm * 60 - h * 3600

print(h, ':', mm // 10, mm % 10, ':', ss // 10, ss % 10, sep='')
7#Разность времен
hh1 = int(input())
mm1 = int(input())
ss1 = int(input())
hh2 = int(input())
mm2 = int(input())
ss2 = int(input())

print((hh2 - hh1) * 3600 + (mm2 - mm1) * 60 + (ss2 - ss1))
8#Автопробег
n = int(input())
m = int(input())

print((m - 1) // n + 1)
9#Симметричное число*
num = int(input())

dig1 = num % 10
dig2 = num % 100 // 10
dig3 = num % 1000 // 100
dig4 = num % 10000 // 1000

result = abs(dig1 - dig4) + abs(dig2 - dig3) + 1
print(result)
10#Максимум из двух*
a = int(input())
b = int(input())

max_ = ((a + b) + abs(a - b)) // 2
print(max_)
11#Проверка на делимость*
a = int(input())
b = int(input())

result = int((a / b - a // b + b / (b + 1)))
yes_no = 'YES' * (result ^ 1) + 'NO' * result
print(yes_no)

