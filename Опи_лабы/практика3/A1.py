print('Введите x1')
x1 = int(input())
print('Введите y1')
y1 = int(input())
print('Введите x2')
x2 = int(input())
print('Введите y2')
y2 = int(input())
if x1 > 0 and y1 > 0 and x2 > 0 and y2 > 0:
    print('Yes, I')
elif x1 < 0 and y1 > 0 and x2 < 0 and y2 > 0:
    print('Yes, II')
elif x1 < 0 and y1 < 0 and x2 < 0 and y2 < 0:
    print('Yes, III')
elif x1 > 0 and y1 < 0 and x2 > 0 and y2 < 0:
    print('Yes, IV')
else:
    print('No')
