from abc import ABC, abstractmethod

# Product
class Canal(ABC):
    @abstractmethod
    def enviar(self, mensaje): ...

# ConcreteProducts
class Email(Canal):
    def enviar(self, mensaje):
        return f"Email: {mensaje}"

class Sms(Canal):
    def enviar(self, mensaje):
        return f"SMS: {mensaje}"

# Creator
class Aviso(ABC):
    @abstractmethod
    def crear_canal(self) -> Canal:  # método fábrica
        ...

    def notificar(self, mensaje):
        canal = self.crear_canal()
        return canal.enviar(mensaje)

# ConcreteCreators
class AvisoEmail(Aviso):
    def crear_canal(self):
        return Email()

class AvisoSms(Aviso):
    def crear_canal(self):
        return Sms()

for aviso in (AvisoEmail(), AvisoSms()):
    print(aviso.notificar("Hola"))
# Email: Hola
# SMS: Hola
