class ServicioNotificaciones:
    def __init__(self, creador):
        self._creador = creador
        self._observadores = []

    def suscribir(self, observador):
        self._observadores.append(observador)

    def cancelar(self, observador):
        self._observadores.remove(observador)

    def enviar(self, mensaje) -> str:
        resultado = self._creador.enviar(mensaje)
        for observador in list(self._observadores):
            observador.actualizar(resultado)
        return resultado
