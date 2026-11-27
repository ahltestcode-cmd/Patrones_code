import copy

class Enemigo:
    def __init__(self, nombre, objetos):
        self.nombre = nombre
        self.objetos = objetos  # una lista

base = Enemigo("Orco", ["espada"])
clon = copy.copy(base)          # copia superficial
clon.objetos.append("escudo")

print(base.objetos)             # ['espada', 'escudo']  <- ¡el original cambió!
print(base.objetos is clon.objetos)  # True: comparten la misma lista
