site = []
password = []
while True:
    print('1.Добавить сайт с паролем для него.')
    print('2. Просмотр списка паролей.')
    step = input('Выберите действие ')
    q = 0
    c = 0
    if step == '1':
        v = 0
        f = 0
        while True:

            s = input('Введите сайт ')
            if s == 'q':
                break
            site.append(s)
            p = input('Введите пароль к сайту ')
            password.append(p)
            v = x = v + 1

    if step == '2':
        for i in site:
            i = site[x - v]
            for a in password:
                a = password[x - v]
            print(i, ':', a)
            v = v - 1

    continue







