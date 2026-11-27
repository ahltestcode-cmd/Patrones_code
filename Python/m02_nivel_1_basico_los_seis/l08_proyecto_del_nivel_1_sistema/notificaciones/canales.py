from abc import ABC, abstractmethod

from notificaciones.configuracion import Configuracion

class Canal(ABC):
    @abstractmethod
    def enviar(self, mensaje) -> str:
        ...

class CanalCorreo(Canal):
    def __init__(self, formato, remitente):
        self._formato = formato
        self._remitente = remitente

    def enviar(self, mensaje) -> str:
        if not mensaje.correo:
            raise ValueError("El mensaje no tiene correo")
        texto = self._formato.dar_formato(mensaje)
        return f"De {self._remitente} a {mensaje.correo}: {texto}"

class CanalSms(Canal):
    def enviar(self, mensaje) -> str:
        if not mensaje.telefono:
            raise ValueError("El mensaje no tiene teléfono")
        return f"SMS a {mensaje.telefono}: {mensaje.cuerpo[:40]}"

class CreadorCanal(ABC):
    @abstractmethod
    def crear_canal(self) -> Canal:
        ...

    def enviar(self, mensaje) -> str:
        return self.crear_canal().enviar(mensaje)

class CreadorCorreo(CreadorCanal):
    def __init__(self, formato):
        self._formato = formato

    def cambiar_formato(self, formato):
        self._formato = formato

    def crear_canal(self) -> Canal:
        return CanalCorreo(self._formato, Configuracion().remitente)

class CreadorSms(CreadorCanal):
    def crear_canal(self) -> Canal:
        return CanalSms()
