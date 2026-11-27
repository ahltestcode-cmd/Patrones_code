class TipoArbol:
    def __init__(self, nombre, textura):
        self._nombre = nombre      # intrínseco: no se modifica
        self._textura = textura

    def dibujar(self, x, y):       # extrínseco llega como parámetro
        return f"{self._nombre} en ({x}, {y})"

class FabricaTipos:
    def __init__(self):
        self._tipos = {}

    def obtener(self, nombre, textura):
        if nombre not in self._tipos:
            self._tipos[nombre] = TipoArbol(nombre, textura)
        return self._tipos[nombre]

    def total(self):
        return len(self._tipos)

class Arbol:
    def __init__(self, x, y, tipo):
        self.x = x
        self.y = y
        self.tipo = tipo           # referencia compartida

    def dibujar(self):
        return self.tipo.dibujar(self.x, self.y)

fabrica = FabricaTipos()
arboles = [
    Arbol(1, 2, fabrica.obtener("pino", "pixel" * 1000)),
    Arbol(5, 7, fabrica.obtener("pino", "pixel" * 1000)),
    Arbol(9, 3, fabrica.obtener("roble", "hoja" * 1000)),
]
print(arboles[0].dibujar())                    # pino en (1, 2)
print(arboles[0].tipo is arboles[1].tipo)      # True
print(fabrica.total())                         # 2
