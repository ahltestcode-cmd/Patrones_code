from pasos import VisitanteDescripcion

class Memento:
    def __init__(self, indice, registro, estado):
        self._indice = indice
        self._registro = tuple(registro)
        self._estado = estado

class Motor:
    def __init__(self, flujo, regla):
        self._pasos = list(flujo)
        self._regla = regla
        self._indice = 0
        self._registro = []
        self.solicitud = None

    @property
    def registro(self):
        return list(self._registro)

    def iniciar(self, solicitud):
        self.solicitud = solicitud
        self._indice = 0
        self._registro = []
        error = self._regla.validar(solicitud)
        if error is not None:
            solicitud.estado = "rechazada"
            solicitud.motivo = error
        elif not self._pasos:
            solicitud.estado = "completada"
        else:
            solicitud.estado = "en_curso"

    def avanzar(self):
        if self.solicitud is None or self.solicitud.estado != "en_curso":
            raise ValueError("El flujo no está en curso")
        paso = self._pasos[self._indice]
        self._registro.append(paso.aceptar(VisitanteDescripcion()))
        self._indice += 1
        if self._indice == len(self._pasos):
            self.solicitud.estado = "completada"

    def crear_memento(self):
        return Memento(self._indice, self._registro, self.solicitud.estado)

    def restaurar(self, memento):
        self._indice = memento._indice
        self._registro = list(memento._registro)
        self.solicitud.estado = memento._estado

class Historial:
    def __init__(self, motor):
        self._motor = motor
        self._pila = []

    def avanzar(self):
        foto = self._motor.crear_memento()
        self._motor.avanzar()
        self._pila.append(foto)

    def deshacer(self):
        if not self._pila:
            return False
        self._motor.restaurar(self._pila.pop())
        return True
