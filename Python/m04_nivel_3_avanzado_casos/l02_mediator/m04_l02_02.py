from abc import ABC, abstractmethod

class Mediador(ABC):
    @abstractmethod
    def notificar(self, emisor, evento):
        ...

class Casilla:
    def __init__(self, mediador):
        self._mediador = mediador
        self.marcada = False

    def marcar(self, valor):
        self.marcada = valor
        self._mediador.notificar(self, "cambio")

class Correo:
    def __init__(self, mediador):
        self._mediador = mediador
        self.texto = ""

    def escribir(self, texto):
        self.texto = texto
        self._mediador.notificar(self, "cambio")

class Boton:
    def __init__(self):
        self.activo = False

class MediadorFormulario(Mediador):
    def __init__(self):
        self.casilla = Casilla(self)
        self.correo = Correo(self)
        self.boton = Boton()

    def notificar(self, emisor, evento):
        # Toda la regla vive aquí
        self.boton.activo = self.casilla.marcada and self.correo.texto != ""

form = MediadorFormulario()
print(form.boton.activo)  # False
form.casilla.marcar(True)
print(form.boton.activo)  # False (falta el correo)
form.correo.escribir("ana@mail.com")
print(form.boton.activo)  # True
form.casilla.marcar(False)
print(form.boton.activo)  # False
