import string

while True:
    login = str(input('Введите логин '))
    allowed = '<,>?/+=~`!@#$%^&*()№' + 'escape'
    y = len(login) - 1
    x = login[y]
    if 6 > len(login):
        print('Неправильный логин')
        continue
    elif len(login) > 20:
        print('Неправильный логин')
        continue
    elif not any(symbol.isdigit() for symbol in login):
        print('Неправильный логин')
        continue
    elif any(symbol in allowed for symbol in login):
        print('Неправильный логин')
    elif x == ".":
        print('Неправильный логин')

    else:
        break
while True:
    password = str(input('Введите пароль '))
    f = 0
    if len(password) != 8:
        print('Длина пароля не равна 8')
        f = 1
    y = password.lower()
    if password == y:
        print('В пароле отсутствуют заглавные буквы')
        f = 1
    z = password.upper()
    if password == z:
        print('В пароле отсутствуют строчные буквы')
        f = 1
    if not any(symbol.isdigit() for symbol in password):
        print('В пароле отсутствуют цифры')
        f = 1
    allowed = string.ascii_uppercase + string.ascii_lowercase + string.digits + '*-#'
    if not all(symbol in allowed for symbol in password):
        print('В пароле используются непредусмотренные символы')
        f = 1
    p = '*-#'
    if not any(symbol in p for symbol in password):
        print('В пароле отсутствуют специальные символы')
        f = 1
    if f == 0:
        break
print("Вы успешно авторизованы")
