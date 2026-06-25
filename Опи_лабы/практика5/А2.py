from random import randint

correctpassword = randint(-100, 100)
x = randint(0, 10)
print('У вас ', x, ' попыток')
password = int(input('Введите пароль '))
while (password != correctpassword and x > 0):
    print('Неверный пароль!')
    y = password - correctpassword
    print('абсолютное значение между паролем и введённым числом = ', y)
    password = int(input('Попробуйте ещё раз) '))
    x = x - 1
    if x == 0:
        print('Вы заблокированы!')
if password == correctpassword:
    print('Вы успешно авторизовались!')
