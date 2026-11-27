import copy

class Enemigo:
    def __init__(self, nombre, vida, objetos):
        self.nombre = nombre
        self.vida = vida
        self.objetos = objetos

    def clonar(self):
        return copy.deepcopy(self)

class RegistroPrototipos:
    def __init__(self):
        self._prototipos = {}

    def registrar(self, clave, prototipo):
        self._prototipos[clave] = prototipo

    def crear(self, clave):
        return self._prototipos[clave].clonar()

registro = RegistroPrototipos()
registro.registrar("orco", Enemigo("Orco", 100, ["espada"]))
registro.registrar("arquero", Enemigo("Arquero", 60, ["arco", "flechas"]))

a = registro.crear("orco")
b = registro.crear("orco")
b.objetos.append("casco")

print(a.objetos)            # ['espada']
print(b.objetos)            # ['espada', 'casco']
print(registro.crear("arquero").nombre)  # Arquero
