login1 = input()
login2 = input()
logins = [login1, login2]
num1 = input()
num2 = input()
nums = [num1, num2]
while True:
    login = input('Введите логин')
    if login in logins:
        num = input('Введите номер вашей машины')
        if num in nums:
            if logins.index(login) == nums.index(num):
                print('Здравствуйте', login, '!')
                break
            else:
                print('Вы ввели регистрационный номер не вашей машины')
        else:
            print('Машины с таким номером нет')
    else:
        print('Вы неправильно ввели логин')
