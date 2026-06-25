text = []
text = input("Введите текст ")
if '.' not in text:
    print("Введён некоректный текст")
else:
    sentences = text.split('.')
    print(sentences)
    print("Индекс первой точки ", text.index('.'))
