while True:
    step = input('''1) Дозаписать в файл введённую с клавиатуры строку
2) Очистить файл
3) Отобразить на экране содержимое файла, имя которого будет введено с
клавиатуры
4) Считать данные из файла в список так, чтобы каждым элементом списка
были строки, разделённые в файле запятыми
5) Заменить в файле введённую подстроку на другую, введённую также с
клавиатуры
6) Удалить подстроку ''')
    if step == '1':
        file = open('fgr', 'a', encoding='utf-8')
        line = input("Введите строку, которую хотите дописать в файл ")
        file.writelines(line + "\n")
        file.close
    elif step == '2':
        file = open('fgr', 'w', encoding='utf-8')
        file.truncate()
    elif step == '3':
        your_file = input('Введите имя вашего файла: ')
        try:
            file = open(your_file, encoding='utf-8')
            for s in file:
                print(s)
        except:
            print('Неверное имя файла')
    elif step == '4':
        file = open('fgr', encoding='utf-8')
        lines = file.read().rstrip().split(",")
        print(lines)
    elif step == '5':
        with open('fgr', encoding='utf-8') as file:
            text = file.read()
            old_str = input('Введите подстроку, которую вы бы хотели заменить:')
            new_str = input('Введите новую подстроку: ')
            if old_str in text:
                new_file = text.replace(old_str, new_str)
        with open('fgr', 'w', encoding='utf-8') as files:
            files.write(new_file)
    elif step == '6':
        with open('fgr', encoding='utf-8') as file:
            text = file.read()
            old_str = input("Введите подстроку, которую вы бы хотели удалить:")
            if old_str in text:
                new_file = text.replace(old_str, '')
            with open('fgr', 'w', encoding='utf-8') as files:
                files.write(new_file)
    else:
        print("Такого пункта в меню нет")
        




