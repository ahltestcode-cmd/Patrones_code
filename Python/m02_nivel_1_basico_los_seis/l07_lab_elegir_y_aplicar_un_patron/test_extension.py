import pytest

from avisos import Inventario, Observador
from descuentos import Carrito, Descuento

class MitadDePrecio(Descuento):
    def aplicar(self, importe: float) -> float:
        return importe / 2

class Contador(Observador):
    def __init__(self) -> None:
        self.avisos = 0

    def actualizar(self, producto: str, cantidad: int) -> None:
        self.avisos += 1

def test_nueva_estrategia_sin_editar_el_carrito():
    carrito = Carrito(MitadDePrecio())
    carrito.anadir(80)
    assert carrito.total() == pytest.approx(40)

def test_nuevo_observador_sin_editar_el_inventario():
    inventario = Inventario()
    contador = Contador()
    inventario.suscribir(contador)
    inventario.establecer_stock("lapiz", 1)
    inventario.establecer_stock("goma", 2)
    assert contador.avisos == 2
