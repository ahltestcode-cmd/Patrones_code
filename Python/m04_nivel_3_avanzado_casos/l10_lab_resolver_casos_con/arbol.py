from collections import deque

class Nodo:
    def __init__(self, nombre):
        self.nombre = nombre
        self._hijos = []

    def agregar(self, hijo):
        self._hijos.append(hijo)
        return self

    def profundidad(self):
        yield self.nombre
        for hijo in self._hijos:
            yield from hijo.profundidad()

    def anchura(self):
        cola = deque([self])
        while cola:
            nodo = cola.popleft()
            yield nodo.nombre
            cola.extend(nodo._hijos)

    def __iter__(self):
        return self.profundidad()
