import string

print('Введите пароль')
x = input()
f = 0
if len(x) != 8:
    print('Длина пароля не равна 8')
    f = 1
y = x.lower()
if x == y:
    print('В пароле отсутствуют заглавные буквы')
    f = 1
z = x.upper()
if x == z:
    print('В пароле отсутствуют строчные буквы')
    f = 1
if not any(symbol.isdigit() for symbol in x):
    print('В пароле отсутствуют цифры')
    f = 1
allowed = string.ascii_uppercase + string.ascii_lowercase + string.digits + '*-#'
if not all(symbol in allowed for symbol in x):
    print('В пароле используются непредусмотренные символы')
    f = 1
p = '*-#'
if not any(symbol in p for symbol in x):
    print('В пароле отсутствуют специальные символы')
    f = 1
if f == 0:
    print('Надежный пароль')
