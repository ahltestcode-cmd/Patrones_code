from abc import ABC, abstractmethod

class Pago(ABC):
    @abstractmethod
    def pagar(self, euros: float) -> str:
        ...

class PasarelaAntigua:
    def realizar_pago_en_centimos(self, centimos: int) -> bool:
        print(f"[Pasarela] cobrando {centimos} céntimos")
        return True

class PasarelaAdapter(Pago):
    def __init__(self, pasarela: PasarelaAntigua) -> None:
        self._pasarela = pasarela

    def pagar(self, euros: float) -> str:
        centimos = round(euros * 100)          # convierte el parámetro
        ok = self._pasarela.realizar_pago_en_centimos(centimos)
        return "Pago aceptado" if ok else "Pago rechazado"  # convierte el resultado

def finalizar_compra(pago: Pago, total: float) -> None:
    # El cliente solo conoce el contrato Pago.
    print(pago.pagar(total))

finalizar_compra(PasarelaAdapter(PasarelaAntigua()), 12.5)
# Salida:
# [Pasarela] cobrando 1250 céntimos
# Pago aceptado
