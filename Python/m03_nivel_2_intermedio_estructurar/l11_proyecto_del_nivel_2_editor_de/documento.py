from abc import ABC, abstractmethod

class Nodo(ABC):
    @abstractmethod
    def render(self) -> str:
        ...

    @abstractmethod
    def contar(self) -> int:
        ...

class Parrafo(Nodo):
    def __init__(self, texto):
        self._texto = texto

    def render(self):
        return self._texto

    def contar(self):
        return 1

class Seccion(Nodo):
    def __init__(self, titulo):
        self._titulo = titulo
        self._hijos = []

    def agregar(self, nodo):
        self._hijos.append(nodo)

    def quitar(self, nodo):
        self._hijos.remove(nodo)

    def obtener(self, indice):
        return self._hijos[indice]

    def reemplazar(self, indice, nodo):
        self._hijos[indice] = nodo

    def render(self):
        lineas = []
        if self._titulo:
            lineas.append("## " + self._titulo)
        for hijo in self._hijos:
            lineas.append(hijo.render())
        return "\n".join(lineas)

    def contar(self):
        return sum(hijo.contar() for hijo in self._hijos)
