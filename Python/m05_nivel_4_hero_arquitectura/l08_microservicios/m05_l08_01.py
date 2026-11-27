from abc import ABC, abstractmethod

class Inventario(ABC):
    @abstractmethod
    def hay_stock(self, producto: str, cantidad: int) -> bool:
        ...

class InventarioLocal(Inventario):
    def __init__(self, stock: dict):
        self._stock = dict(stock)

    def hay_stock(self, producto: str, cantidad: int) -> bool:
        return self._stock.get(producto, 0) >= cantidad

class ServicioPedidos:
    def __init__(self, inventario: Inventario):
        self._inventario = inventario

    def crear_pedido(self, producto: str, cantidad: int) -> str:
        if not self._inventario.hay_stock(producto, cantidad):
            return "rechazado: sin stock"
        return "aceptado"

servicio = ServicioPedidos(InventarioLocal({"lapiz": 10}))
print(servicio.crear_pedido("lapiz", 3))   # aceptado
print(servicio.crear_pedido("lapiz", 50))  # rechazado: sin stock
