from abc import ABC, abstractmethod

class Observador(ABC):
    @abstractmethod
    def actualizar(self, temperatura: float) -> None:
        ...

class Estacion:
    def __init__(self):
        self._observadores: list[Observador] = []

    def suscribir(self, obs: Observador) -> None:
        if obs not in self._observadores:
            self._observadores.append(obs)

    def cancelar(self, obs: Observador) -> None:
        if obs in self._observadores:
            self._observadores.remove(obs)

    def medir(self, temperatura: float) -> None:
        self._notificar(temperatura)

    def _notificar(self, temperatura: float) -> None:
        for obs in list(self._observadores):  # copia: permite cancelar durante el aviso
            obs.actualizar(temperatura)

class Pantalla(Observador):
    def actualizar(self, temperatura: float) -> None:
        print(f"Pantalla: {temperatura} grados")

class Alarma(Observador):
    def actualizar(self, temperatura: float) -> None:
        if temperatura > 30:
            print("Alarma: demasiado calor")

estacion = Estacion()
pantalla = Pantalla()
estacion.suscribir(pantalla)
estacion.suscribir(Alarma())

estacion.medir(35)
# Pantalla: 35 grados
# Alarma: demasiado calor

estacion.cancelar(pantalla)
estacion.medir(20)
# (no se imprime nada: la pantalla se dio de baja y la alarma no salta)
