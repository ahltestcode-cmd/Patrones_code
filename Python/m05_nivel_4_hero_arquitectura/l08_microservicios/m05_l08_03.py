class InventarioCaido:
    def hay_stock(self, producto: str, cantidad: int) -> bool:
        return False

class InventarioEspia:
    def __init__(self):
        self.consultas = []

    def hay_stock(self, producto: str, cantidad: int) -> bool:
        self.consultas.append((producto, cantidad))
        return True

class ServicioPedidos:
    def __init__(self, inventario):
        self._inventario = inventario

    def crear_pedido(self, producto: str, cantidad: int) -> str:
        if not self._inventario.hay_stock(producto, cantidad):
            return "rechazado: sin stock"
        return "aceptado"

espia = InventarioEspia()
assert ServicioPedidos(espia).crear_pedido("lapiz", 2) == "aceptado"
assert espia.consultas == [("lapiz", 2)]
assert ServicioPedidos(InventarioCaido()).crear_pedido("lapiz", 2) == "rechazado: sin stock"
print("pruebas OK")  # pruebas OK
