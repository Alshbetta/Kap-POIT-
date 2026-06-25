print('Введите количество секунд')
secundes = int(input())
m = secundes // 60
s = secundes - m * 60
hours = m // 60
m = m - hours * 60
print('{}:{:02}:{:02}'.format(hours, m, s))
input('press "F" for exit')
