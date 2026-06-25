import time

timer = int(input('На какое время задать таймер(в секундах) '))
while timer > 0:
    time.sleep(1)
    m = timer // 60
    s = timer - m * 60
    hours = m // 60
    m = m - hours * 60
    print('{}:{:02}:{:02}'.format(hours, m, s))
    timer = timer - 1
print('С Новым Годом!')

