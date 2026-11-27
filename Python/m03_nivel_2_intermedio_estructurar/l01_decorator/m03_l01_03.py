from abc import ABC, abstractmethod

class Enviador(ABC):
    @abstractmethod
    def enviar(self, mensaje: str) -> str: ...

class EnviadorBasico(Enviador):
    def enviar(self, mensaje: str) -> str:
        return f"enviado: {mensaje}"

class EnviadorConLog(Enviador):
    def __init__(self, interno: Enviador):
        self._interno = interno

    def enviar(self, mensaje: str) -> str:
        print(f"[log] enviando '{mensaje}'")
        resultado = self._interno.enviar(mensaje)
        print(f"[log] resultado: {resultado}")
        return resultado

class EnviadorMayusculas(Enviador):
    def __init__(self, interno: Enviador):
        self._interno = interno

    def enviar(self, mensaje: str) -> str:
        return self._interno.enviar(mensaje.upper())

enviador = EnviadorConLog(EnviadorMayusculas(EnviadorBasico()))
enviador.enviar("hola")
# [log] enviando 'hola'
# [log] resultado: enviado: HOLA
