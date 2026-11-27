import copy

class Enemigo:
    def __init__(self, nombre, objetos):
        self.nombre = nombre
        self.objetos = objetos

    def clonar(self):
        return copy.deepcopy(self)  # copia profunda

base = Enemigo("Orco", ["espada"])
clon = base.clonar()
clon.objetos.append("escudo")

print(base.objetos)                  # ['espada']
print(clon.objetos)                  # ['espada', 'escudo']
print(base.objetos is clon.objetos)  # False
