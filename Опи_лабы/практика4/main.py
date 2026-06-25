while True:
    login = str(input('Введите логин '))
    if 6 > len(login):
        print('Неправильный логин')
        continue
    elif len(login) >20:
        print('Неправильный логин')
        continue
    elif not any(symbol.isdigit() for symbol in login) :
        print('Неправильный логин')
        continue
    elif
    else:
        break

print('cool')

