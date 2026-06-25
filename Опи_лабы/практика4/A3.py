y = 0
while True:
    x = float(input('Введите число '))
    if x != 0:
        amount = y + x
        y = amount
        print('Сумма чисел равна ', amount)
    if x == 0:
        print('Счёт закончен')
        break
print('Сумма чисел равна ', amount)
