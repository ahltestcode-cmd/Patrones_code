from abc import ABC, abstractmethod

class Texto(ABC):
    @abstractmethod
    def leer(self): ...

class Documento(Texto):
    def leer(self):
        print("Leyendo del disco")
        return "hola"

class Mayusculas(Texto):  # Decorator: añade comportamiento
    def __init__(self, interno):
        self.interno = interno

    def leer(self):
        return self.interno.leer().upper()  # siempre delega

class ConCache(Texto):  # Proxy: controla el acceso
    def __init__(self, real):
        self.real = real
        self.guardado = None

    def leer(self):
        if self.guardado is None:
            self.guardado = self.real.leer()  # delega solo la primera vez
        return self.guardado

print(Mayusculas(Documento()).leer())
# Leyendo del disco
# HOLA

cache = ConCache(Documento())
cache.leer()  # Leyendo del disco
cache.leer()  # no imprime nada: no delegó
