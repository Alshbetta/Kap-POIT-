operation = input('Выберите нужную операцию ("+" - сложение, "-" - вычетание, "*" - умножение, "/" - деление) ')
x = float(input('Введите первое число '))
y = float(input('Введите второе число '))
if operation == '+':
    rslt = x + y
    print(x, operation, y, ' = ', round(rslt, 2))
if operation == '-':
    rslt = x - y
    print(x, operation, y, ' = ', round(rslt, 2))
if operation == '/':
    rslt = x / y
    print(x, operation, y, ' = ', round(rslt, 2))
if operation == '*':
    rslt = x * y
    print(x, operation, y, ' = ', round(rslt, 2))
