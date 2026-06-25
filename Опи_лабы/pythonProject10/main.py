x = "Я - арка края"
x = x.lower()
x = x.replace(' ', '')
x = x.replace('-', '')
y = len(x)
if y % 2 != 0:
    f = int((y / 2) + 1)
z = f
print(f)
k = 0
while z != 1 and k != 1:
    if x[f - z] == x[y - (f - z + 1)]:
        z = z - 1
    else:
        k = 1
if k == 0:
    print("Yes")
if k == 1:
    print('No')
