import pytest
from pedidos import (Articulos, Descuento, DescuentoEmpleado, DescuentoVip,
                     Express, Pedido, Regalo)

class MitadFalsa(Descuento):
    def aplicar(self, importe):
        return importe / 2

def test_total_sin_descuento():
    assert Pedido(Articulos(100)).total() == 100

def test_total_vip_con_extras():
    pedido = Pedido(Regalo(Express(Articulos(100))), DescuentoVip())
    assert pedido.total() == pytest.approx(97.2)

def test_total_empleado():
    assert Pedido(Articulos(100), DescuentoEmpleado()).total() == pytest.approx(80)

def test_pedido_delega_en_la_estrategia():
    assert Pedido(Articulos(100), MitadFalsa()).total() == 50

def test_descripcion_de_extras_apilados():
    servicio = Regalo(Express(Articulos(100)))
    assert servicio.descripcion() == "articulos + express + regalo"

def test_flujo_pagar_enviar():
    p = Pedido(Articulos(100))
    p.pagar()
    p.enviar()
    assert p.estado == "enviado"

def test_no_enviar_sin_pagar():
    with pytest.raises(ValueError, match="No se puede enviar en estado nuevo"):
        Pedido(Articulos(100)).enviar()

def test_no_pagar_dos_veces():
    p = Pedido(Articulos(100))
    p.pagar()
    with pytest.raises(ValueError):
        p.pagar()

def test_no_pagar_enviado():
    p = Pedido(Articulos(100))
    p.pagar()
    p.enviar()
    with pytest.raises(ValueError, match="enviado"):
        p.pagar()
