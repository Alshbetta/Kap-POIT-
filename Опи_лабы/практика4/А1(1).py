correctlogin = input()
correctpassword = input()
login = input('Введите логин ')
while login != correctlogin:
    print('Неверный логин')
    login = input('Попробуйте ещё раз ')
    if login == correctlogin:
        break
password1 = input('Введите пароль ')
while True:
    if password1 != correctpassword:
        print('Неверный пароль')
        password1 = input('Введите пароль ')
    if password1 == correctpassword:
        password2 = input('Подтвердите пароль ')
        if password2 == password1:
            break
        else:
            continue
print('Вы успешно авторизованы!')
