import time

f = 3
n = 3
logins = []
passwords = []
log_pas = open('logins_passwords.py', 'r')
log_pas = log_pas.read()

l_p1 = log_pas.split('\n')
for line in l_p1:
    l = line.split(':')
    logins.append(l[0])
    passwords.append(l[1])
while (n >= 0 and n <= 3):
    if n == 0:
        if f == 3:
            print("Превышен лимит попыток. Вы заблокированы на одну минуту")
            time.sleep(60 * 1)
            f = f - 1
            continue
        if f == 2:
            print("Превышен лимит попыток. Вы заблокированы на три минутыё")
            time.sleep(180 * 1)
            continue
        if f == 1:
            print("Вы заблокированы навсегда")
            break
        continue
    login = input("Введите логин: ")
    if login in logins:
        i_l = logins.index(login)
        password = input("Введите пароль: ")
        if password == passwords[i_l]:
            print("Вы успешно авторизованы)")
            break
        else:
            print("Пароль не верный. Попробуйте ещё раз)")
            n = n - 1
            continue
    else:
        print("Логин не верный(")
        n = n - 1
        continue









