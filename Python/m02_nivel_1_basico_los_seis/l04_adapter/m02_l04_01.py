from abc import ABC, abstractmethod

class Pago(ABC):
    """Contrato que espera el cliente."""

    @abstractmethod
    def pagar(self, euros: float) -> str:
        ...

class PasarelaAntigua:
    """Clase externa: NO la podemos modificar."""

    def realizar_pago_en_centimos(self, centimos: int) -> bool:
        print(f"[Pasarela] cobrando {centimos} céntimos")
        return True

# El cliente no puede hacer esto: PasarelaAntigua no es un Pago
# y no tiene el método pagar().
print(hasattr(PasarelaAntigua(), "pagar"))  # False
