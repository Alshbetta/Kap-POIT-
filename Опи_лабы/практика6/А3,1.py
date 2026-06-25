case = []
while True:
    print("Выберите желаемую команду")
    print("1) добавить в список какое-либо дело")
    print("2) вывести список дел с их индексами")
    print("3) удалить дело по индексу")
    command = input()
    if command == "1":
        thing = input("Введите дело ")
        case.append(thing)
    elif command == "2":
        c = 0
        for i in case:
            i = case[c]
            c = c + 1
            print(c, ")", i)

    elif command == "3":
        num = int(input("Введите номер дела, которое хотите удалить "))
        if ((num - 1) > (c - 1)) or ((num - 1) < 0):
            print('Дела под таким номер нет')
            continue
        del case[num - 1]
    continue




