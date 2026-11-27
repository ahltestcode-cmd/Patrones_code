from abc import ABC, abstractmethod

class Estado(ABC):
    @abstractmethod
    def play(self, reproductor): ...
    @abstractmethod
    def pausa(self, reproductor): ...
    @abstractmethod
    def parar(self, reproductor): ...

class Parado(Estado):
    def play(self, reproductor):
        print("Empieza la música")
        reproductor.cambiar_estado(Reproduciendo())
    def pausa(self, reproductor):
        print("Nada que pausar")
    def parar(self, reproductor):
        print("Ya está parado")

class Reproduciendo(Estado):
    def play(self, reproductor):
        print("Ya está sonando")
    def pausa(self, reproductor):
        print("En pausa")
        reproductor.cambiar_estado(EnPausa())
    def parar(self, reproductor):
        print("Parado")
        reproductor.cambiar_estado(Parado())

class EnPausa(Estado):
    def play(self, reproductor):
        print("Se reanuda")
        reproductor.cambiar_estado(Reproduciendo())
    def pausa(self, reproductor):
        print("Ya está en pausa")
    def parar(self, reproductor):
        print("Parado")
        reproductor.cambiar_estado(Parado())

class Reproductor:
    def __init__(self):
        self._estado = Parado()

    def cambiar_estado(self, estado):
        self._estado = estado

    @property
    def estado(self):
        return self._estado

    def play(self):
        self._estado.play(self)
    def pausa(self):
        self._estado.pausa(self)
    def parar(self):
        self._estado.parar(self)

r = Reproductor()
r.play()    # Empieza la música
r.pausa()   # En pausa
r.pausa()   # Ya está en pausa
r.play()    # Se reanuda
r.parar()   # Parado
