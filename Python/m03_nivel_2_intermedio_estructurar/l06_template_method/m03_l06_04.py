from abc import ABC, abstractmethod

class Informe(ABC):
    def generar(self, datos):
        partes = [self.cabecera()]
        partes += [self.fila(d) for d in datos]
        partes.append(self.pie())
        return "\n".join(partes)
    @abstractmethod
    def cabecera(self): ...
    @abstractmethod
    def fila(self, dato): ...
    @abstractmethod
    def pie(self): ...

class InformeEspia(Informe):
    def __init__(self):
        self.llamadas = []
    def cabecera(self):
        self.llamadas.append("cabecera"); return "C"
    def fila(self, dato):
        self.llamadas.append(f"fila:{dato}"); return "F"
    def pie(self):
        self.llamadas.append("pie"); return "P"

espia = InformeEspia()
espia.generar(["x", "y"])
assert espia.llamadas == ["cabecera", "fila:x", "fila:y", "pie"]
print("Orden correcto:", espia.llamadas)
# Orden correcto: ['cabecera', 'fila:x', 'fila:y', 'pie']
