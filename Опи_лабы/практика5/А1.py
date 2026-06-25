x = int(input('Ведите размер списка '))
sum = []
spch = []
spnch = []
c = x
y = 0
z = 1
f = 0
while x > 0:
    spch.append(y)
    spnch.append(z)
    sum.append(0)
    z = z + 2
    y = y + 2
    x = x - 1
print(spch)
print(spnch)
while c > 0:
    sum[f] = spch[f] * spnch[f]
    f = f + 1
    c = c - 1
print(sum)