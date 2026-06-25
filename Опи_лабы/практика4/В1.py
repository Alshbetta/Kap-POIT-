from random import randint

point = 0


def level1():
    z = 100
    for x in range(100):
        x = randint(0, 10)
        y = float(input('Введите предпологаемое число '))
        if x == y:
            print('Вы угадали число!')
            point = point + 1
        if x != y:
            print('Осталось ', z - 1, 'попыток(-ка)')
            print('try again ')
            z = z - 1


def level2():
    z = 30
    for x in range(30):
        x = randint(0, 10)
        y = float(input('Введите предпологаемое число '))
        if x == y:
            print('Вы угадали число!')
            point = point + 1
        if x != y:
            print('Осталось ', z - 1, 'попыток(-ка)')
            print('try again ')
            z = z - 1


def level3():
    z = 10
    for x in range(10):
        x = randint(0, 10)
        y = float(input('Введите предпологаемое число '))
        if x == y:
            print('Вы угадали число!')
            point = point + 1
        if x != y:
            print('Осталось ', z - 1, 'попыток(-ка)')
            print('try again ')
            z = z - 1


level = input('Введите уровень сложности (лёгкий, средний, сложный) ')
if level == 'лёгкий':
    level1()
    print('Количество очков - ', point)
if level == 'средний':
    level2()
    print('Количество очков - ', point)
if level == 'сложный':
    level3()
    print('Количество очков - ', point)
