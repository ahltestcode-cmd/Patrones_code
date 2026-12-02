from abc import ABC, abstractmethod

class Notificador(ABC):
    @abstractmethod
    def enviar(self, destino, texto): ...

class Correo(Notificador):
    def enviar(self, destino, texto):
        print(f"Correo a {destino}: {texto}")

class Sms(Notificador):
    def enviar(self, destino, texto):
        print(f"SMS a {destino}: {texto}")

class Pedido:
    def __init__(self, cliente, notificador: Notificador):
        self.cliente = cliente
        self.notificador = notificador

    def confirmar(self):
        self.notificador.enviar(self.cliente, "Pedido confirmado")

Pedido("ana@mail.com", Correo()).confirmar()  # Correo a ana@mail.com: Pedido confirmado
Pedido("600123456", Sms()).confirmar()        # SMS a 600123456: Pedido confirmado
