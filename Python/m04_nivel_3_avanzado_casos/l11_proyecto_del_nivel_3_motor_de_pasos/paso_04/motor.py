from pasos import VisitanteDescripcion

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
