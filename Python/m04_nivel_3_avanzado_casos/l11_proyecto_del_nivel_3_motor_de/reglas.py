from abc import ABC, abstractmethod

class Regla(ABC):
    def __init__(self):
        self._siguiente = None

    def enlazar(self, siguiente):
        self._siguiente = siguiente
        return siguiente

    def validar(self, solicitud):
        error = self._comprobar(solicitud)
        if error is not None:
            return error
        if self._siguiente is not None:
            return self._siguiente.validar(solicitud)
        return None

    @abstractmethod
    def _comprobar(self, solicitud):
        ...

class ReglaSolicitante(Regla):
    def _comprobar(self, solicitud):
        if not solicitud.solicitante.strip():
            return "Falta el solicitante"
        return None

class ReglaImportePositivo(Regla):
    def _comprobar(self, solicitud):
        if solicitud.importe <= 0:
            return "El importe debe ser positivo"
        return None

class ReglaLimite(Regla):
    def __init__(self, maximo):
        super().__init__()
        self._maximo = maximo

    def _comprobar(self, solicitud):
        if solicitud.importe > self._maximo:
            return f"El importe supera el límite de {self._maximo}"
        return None
