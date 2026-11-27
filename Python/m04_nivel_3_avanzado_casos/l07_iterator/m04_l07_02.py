from abc import ABC, abstractmethod

class Iterador(ABC):
    @abstractmethod
    def hay_siguiente(self):
        ...

    @abstractmethod
    def siguiente(self):
        ...

class IteradorPlaylist(Iterador):
    def __init__(self, canciones):
        self._canciones = canciones
        self._posicion = 0

    def hay_siguiente(self):
        return self._posicion < len(self._canciones)

    def siguiente(self):
        titulo = self._canciones[self._posicion]
        self._posicion += 1
        return titulo

class Playlist:
    def __init__(self):
        self._canciones = []

    def agregar(self, titulo):
        self._canciones.append(titulo)

    def crear_iterador(self):
        return IteradorPlaylist(list(self._canciones))  # copia

lista = Playlist()
lista.agregar("Alba")
lista.agregar("Marea")

it = lista.crear_iterador()
while it.hay_siguiente():
    print(it.siguiente())
# Alba
# Marea
