from abc import ABC, abstractmethod

class Visitante(ABC):
    @abstractmethod
    def visitar_archivo(self, archivo):
        ...

    @abstractmethod
    def visitar_carpeta(self, carpeta):
        ...

class Elemento(ABC):
    @abstractmethod
    def aceptar(self, visitante):
        ...

class Archivo(Elemento):
    def __init__(self, nombre, tamano):
        self.nombre = nombre
        self.tamano = tamano

    def aceptar(self, visitante):
        return visitante.visitar_archivo(self)

class Carpeta(Elemento):
    def __init__(self, nombre, hijos=None):
        self.nombre = nombre
        self.hijos = list(hijos or [])

    def aceptar(self, visitante):
        return visitante.visitar_carpeta(self)
