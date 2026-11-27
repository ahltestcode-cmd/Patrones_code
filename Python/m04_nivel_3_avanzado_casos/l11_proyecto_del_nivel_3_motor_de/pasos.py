from abc import ABC, abstractmethod

class Visitante(ABC):
    @abstractmethod
    def visitar_aprobacion(self, paso):
        ...

    @abstractmethod
    def visitar_automatico(self, paso):
        ...

class Paso(ABC):
    def __init__(self, nombre):
        self.nombre = nombre

    @abstractmethod
    def aceptar(self, visitante):
        ...

class PasoAprobacion(Paso):
    def __init__(self, nombre, rol):
        super().__init__(nombre)
        self.rol = rol

    def aceptar(self, visitante):
        return visitante.visitar_aprobacion(self)

class PasoAutomatico(Paso):
    def __init__(self, nombre, accion):
        super().__init__(nombre)
        self.accion = accion

    def aceptar(self, visitante):
        return visitante.visitar_automatico(self)

class VisitanteDescripcion(Visitante):
    def visitar_aprobacion(self, paso):
        return f"Aprobar '{paso.nombre}' ({paso.rol})"

    def visitar_automatico(self, paso):
        return f"Ejecutar '{paso.nombre}' -> {paso.accion}"

class VisitanteContador(Visitante):
    def __init__(self):
        self.aprobaciones = 0
        self.automaticos = 0

    def visitar_aprobacion(self, paso):
        self.aprobaciones += 1
        return ""

    def visitar_automatico(self, paso):
        self.automaticos += 1
        return ""
