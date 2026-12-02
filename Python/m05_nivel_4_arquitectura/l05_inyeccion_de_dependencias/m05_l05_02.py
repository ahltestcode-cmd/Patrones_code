from abc import ABC, abstractmethod

class Emisor(ABC):
    @abstractmethod
    def enviar(self, destino, texto):
        ...

class EmisorCorreo(Emisor):
    def enviar(self, destino, texto):
        print(f"Correo a {destino}: {texto}")

class EmisorSms(Emisor):
    def enviar(self, destino, texto):
        print(f"SMS a {destino}: {texto}")

class ServicioBienvenida:
    def __init__(self, emisor: Emisor):
        self._emisor = emisor  # recibida, no creada

    def dar_bienvenida(self, usuario):
        self._emisor.enviar(usuario, f"Hola, {usuario}")

ServicioBienvenida(EmisorCorreo()).dar_bienvenida("ana")
# Salida: Correo a ana: Hola, ana
ServicioBienvenida(EmisorSms()).dar_bienvenida("ana")
# Salida: SMS a ana: Hola, ana
