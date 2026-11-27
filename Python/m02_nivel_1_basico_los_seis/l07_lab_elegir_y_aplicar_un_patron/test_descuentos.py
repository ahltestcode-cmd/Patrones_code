import pytest

from descuentos import Carrito, Descuento, Fijo, Porcentaje, SinDescuento

def carrito_de_100(descuento):
    carrito = Carrito(descuento)
    carrito.anadir(60)
    carrito.anadir(40)
    return carrito

def test_sin_descuento():
    assert carrito_de_100(SinDescuento()).total() == pytest.approx(100)

def test_porcentaje():
    assert carrito_de_100(Porcentaje(10)).total() == pytest.approx(90)

def test_fijo_no_baja_de_cero():
    carrito = Carrito(Fijo(50))
    carrito.anadir(20)
    assert carrito.total() == 0

def test_cambiar_descuento_en_ejecucion():
    carrito = carrito_de_100(SinDescuento())
    carrito.cambiar_descuento(Fijo(30))
    assert carrito.total() == pytest.approx(70)

def test_contexto_con_estrategia_falsa():
    class Falso(Descuento):
        def aplicar(self, importe):
            return 42.0

    carrito = Carrito(Falso())
    carrito.anadir(10)
    assert carrito.total() == 42.0
