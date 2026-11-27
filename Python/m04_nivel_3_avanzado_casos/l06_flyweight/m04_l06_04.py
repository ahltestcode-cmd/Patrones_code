class TipoArbol:
    def __init__(self, nombre):
        self.nombre = nombre

class FabricaTipos:
    def __init__(self):
        self._tipos = {}

    def obtener(self, nombre):
        if nombre not in self._tipos:
            self._tipos[nombre] = TipoArbol(nombre)
        return self._tipos[nombre]

    def total(self):
        return len(self._tipos)

fabrica = FabricaTipos()
for _ in range(1000):
    fabrica.obtener("pino")
assert fabrica.obtener("pino") is fabrica.obtener("pino")
assert fabrica.total() == 1
print("Pruebas correctas")  # Pruebas correctas
