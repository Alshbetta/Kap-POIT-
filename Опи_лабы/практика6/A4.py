operation = []
while True:
    x = int(input('''Выберите номер действия:
    1) Суммирование;
    2) Произведение;
    3) Разность;
    4) Деление с выводом остатка от деления и целой части отдельно;
    5) Степень; '''))
    if x == 1:
        a = int(input('Введите первое число '))
        b = int(input('Введите второе число '))
        c = a + b
        operation.append(str(a) + '+' + str(b) + '=' + str(c))
        print(operation)
    if x == 2:
        a = int(input('Введите первое число '))
        b = int(input('Введите второе число '))
        c = a * b
        operation.append(str(a) + '*' + str(b) + '=' + str(c))
        print(operation)
    if x == 3:
        a = int(input('Введите первое число '))
        b = int(input('Введите второе число '))
        c = a - b
        operation.append(str(a) + '-' + str(b) + '=' + str(c))
        print(operation)
    if x == 4:
        a = int(input('Введите первое число '))
        b = int(input('Введите второе число '))
        c = int(a / b)
        v = a % b
        operation.append(str(a) + '*' + str(b) + '=' + str(c) + ' остаток ' + str(v))
        print(operation)
    if x == 5:
        a = int(input('Введите число '))
        b = int(input('Введите степень '))
        c = a ^ b
        operation.append(str(a) + '^' + str(b) + '=' + str(c))
        print(operation)




