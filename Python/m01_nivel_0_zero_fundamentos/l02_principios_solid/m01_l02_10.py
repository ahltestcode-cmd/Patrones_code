from abc import ABC, abstractmethod

class Canal(ABC):
    @abstractmethod
    def enviar(self, texto): ...

class CorreoSmtp(Canal):
    def enviar(self, texto):
        print(f"SMTP: {texto}")

class Sms(Canal):
    def enviar(self, texto):
        print(f"SMS: {texto}")

class Registro:
    def __init__(self, canal: Canal):
        self.canal = canal  # se entrega desde fuera

    def alta(self, nombre):
        self.canal.enviar(f"Bienvenido {nombre}")

Registro(CorreoSmtp()).alta("Ana")  # SMTP: Bienvenido Ana
Registro(Sms()).alta("Ana")         # SMS: Bienvenido Ana
