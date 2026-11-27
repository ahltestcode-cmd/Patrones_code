from abc import ABC, abstractmethod

class Termometro(ABC):
    """Target: lo que espera el cliente."""

    @abstractmethod
    def grados_celsius(self) -> float: ...

class SensorLegado:
    """Adaptee: clase del proveedor, no se modifica."""

    def __init__(self, lectura_f: float) -> None:
        self._lectura_f = lectura_f

    def leer_fahrenheit(self) -> float:
        return self._lectura_f

class AdaptadorSensorLegado(Termometro):
    def __init__(self, sensor: SensorLegado) -> None:
        self._sensor = sensor

    def grados_celsius(self) -> float:
        return (self._sensor.leer_fahrenheit() - 32) * 5 / 9
