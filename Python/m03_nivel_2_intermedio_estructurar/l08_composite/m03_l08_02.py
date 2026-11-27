from abc import ABC, abstractmethod

class Componente(ABC):
    def __init__(self, nombre):
        self.nombre = nombre

    @abstractmethod
    def tamano(self):
        ...

    @abstractmethod
    def mostrar(self, nivel=0):
        ...

class Archivo(Componente):
    def __init__(self, nombre, tamano):
        super().__init__(nombre)
        self._tamano = tamano

    def tamano(self):
        return self._tamano

    def mostrar(self, nivel=0):
        print("  " * nivel + f"{self.nombre} ({self._tamano})")

class Carpeta(Componente):
    def __init__(self, nombre):
        super().__init__(nombre)
        self._hijos = []

    def agregar(self, hijo):
        self._hijos.append(hijo)
        return self

    def quitar(self, hijo):
        self._hijos.remove(hijo)

    def tamano(self):
        return sum(h.tamano() for h in self._hijos)

    def mostrar(self, nivel=0):
        print("  " * nivel + f"{self.nombre}/ ({self.tamano()})")
        for h in self._hijos:
            h.mostrar(nivel + 1)

raiz = Carpeta("raiz")
fotos = Carpeta("fotos")
fotos.agregar(Archivo("playa.jpg", 300)).agregar(Archivo("monte.jpg", 200))
raiz.agregar(Archivo("notas.txt", 5)).agregar(fotos)

raiz.mostrar()
# raiz/ (505)
#   notas.txt (5)
#   fotos/ (500)
#     playa.jpg (300)
#     monte.jpg (200)
print(raiz.tamano())  # 505
print(fotos.tamano())  # 500
