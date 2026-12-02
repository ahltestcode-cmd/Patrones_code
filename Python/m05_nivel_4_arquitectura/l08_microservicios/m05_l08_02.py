from abc import ABC, abstractmethod

class Inventario(ABC):
    @abstractmethod
    def hay_stock(self, producto: str, cantidad: int) -> bool:
        ...

class ErrorDeRed(Exception):
    pass

class RedSimulada:
    """Hace de servidor remoto de inventario."""

    def __init__(self, caida: bool = False):
        self.caida = caida

    def peticion(self, producto: str, cantidad: int) -> dict:
        if self.caida:
            raise ErrorDeRed("el servicio no responde")
        return {"disponible": producto == "lapiz" and cantidad <= 10}

class InventarioRemoto(Inventario):
    def __init__(self, red: RedSimulada):
        self._red = red

    def hay_stock(self, producto: str, cantidad: int) -> bool:
        try:
            return self._red.peticion(producto, cantidad)["disponible"]
        except ErrorDeRed:
            return False  # decisión de negocio: ante la duda, no vender

class ServicioPedidos:
    def __init__(self, inventario: Inventario):
        self._inventario = inventario

    def crear_pedido(self, producto: str, cantidad: int) -> str:
        if not self._inventario.hay_stock(producto, cantidad):
            return "rechazado: sin stock"
        return "aceptado"

print(ServicioPedidos(InventarioRemoto(RedSimulada())).crear_pedido("lapiz", 3))  # aceptado
print(ServicioPedidos(InventarioRemoto(RedSimulada(caida=True))).crear_pedido("lapiz", 3))  # rechazado: sin stock
