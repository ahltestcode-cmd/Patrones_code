import tracemalloc

class ArbolPesado:
    def __init__(self, x, y, nombre, textura):
        self.x, self.y = x, y
        self.nombre = nombre
        self.textura = textura

class TipoArbol:
    def __init__(self, nombre, textura):
        self.nombre = nombre
        self.textura = textura

class Arbol:
    def __init__(self, x, y, tipo):
        self.x, self.y = x, y
        self.tipo = tipo

def medir(construir):
    tracemalloc.start()
    datos = construir()
    actual, _ = tracemalloc.get_traced_memory()
    tracemalloc.stop()
    return actual // 1024, datos  # KB

N = 100_000

def sin_patron():
    # "pixel" * 1000 crea una cadena nueva en cada vuelta
    return [ArbolPesado(i, i, "pino", "pixel" * 1000) for i in range(N)]

def con_patron():
    tipo = TipoArbol("pino", "pixel" * 1000)
    return [Arbol(i, i, tipo) for i in range(N)]

kb1, a = medir(sin_patron)
kb2, b = medir(con_patron)
print(f"Sin Flyweight: {kb1} KB")  # cientos de miles de KB
print(f"Con Flyweight: {kb2} KB")  # unos pocos miles de KB
print(kb2 < kb1)                   # True
