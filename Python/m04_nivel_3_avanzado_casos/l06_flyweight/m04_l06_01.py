class ArbolPesado:
    def __init__(self, x, y, tipo, textura):
        self.x = x
        self.y = y
        self.tipo = tipo
        self.textura = textura  # cada árbol guarda su copia

textura = "pixel" * 1000  # unos 5 000 caracteres
arboles = [ArbolPesado(i, i, "pino", textura[:]) for i in range(3)]
print(len(arboles))  # 3
