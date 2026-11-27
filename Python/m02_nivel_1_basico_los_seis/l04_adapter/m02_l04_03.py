from abc import ABC, abstractmethod

class Pago(ABC):
    @abstractmethod
    def pagar(self, euros: float) -> str: ...

class PasarelaAdapter(Pago):
    def __init__(self, pasarela) -> None:
        self._pasarela = pasarela

    def pagar(self, euros: float) -> str:
        ok = self._pasarela.realizar_pago_en_centimos(round(euros * 100))
        return "Pago aceptado" if ok else "Pago rechazado"

class PasarelaFalsa:
    """Doble de prueba: guarda lo que recibe y devuelve lo que le digamos."""

    def __init__(self, resultado: bool) -> None:
        self.resultado = resultado
        self.recibido = None

    def realizar_pago_en_centimos(self, centimos: int) -> bool:
        self.recibido = centimos
        return self.resultado

falsa = PasarelaFalsa(True)
adaptador = PasarelaAdapter(falsa)
assert isinstance(adaptador, Pago)
assert adaptador.pagar(0.1 + 0.2) == "Pago aceptado"
assert falsa.recibido == 30
assert PasarelaAdapter(PasarelaFalsa(False)).pagar(5) == "Pago rechazado"
print("Todas las comprobaciones pasan")  # Todas las comprobaciones pasan
