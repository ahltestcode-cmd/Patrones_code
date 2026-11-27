import copy

class Flujo:
    def __init__(self, nombre):
        self.nombre = nombre
        self._pasos = []

    def agregar(self, paso):
        self._pasos.append(paso)
        return self

    def __len__(self):
        return len(self._pasos)

    def __iter__(self):
        yield from self._pasos

    def inverso(self):
        yield from reversed(self._pasos)

    def aceptar(self, visitante):
        return [paso.aceptar(visitante) for paso in self]

    def clonar(self, nombre):
        copia = copy.deepcopy(self)
        copia.nombre = nombre
        return copia
