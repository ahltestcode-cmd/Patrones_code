import pytest
from pedidos import (Descuento, DescuentoEmpleado, DescuentoVip, Pedido,
                     PedidoRegaloExpress)

class MitadFalsa(Descuento):
    def aplicar(self, importe):
        return importe / 2

def test_total_normal():
    assert Pedido(100).total() == 100

def test_total_vip_regalo_express():
    assert PedidoRegaloExpress(100, DescuentoVip()).total() == pytest.approx(97.2)

def test_total_empleado():
    assert Pedido(100, DescuentoEmpleado()).total() == pytest.approx(80)

def test_pedido_delega_en_la_estrategia():
    assert Pedido(100, MitadFalsa()).total() == 50

def test_flujo_pagar_enviar():
    p = Pedido(100)
    p.pagar()
    p.enviar()
    assert p.estado == "enviado"

def test_no_enviar_sin_pagar():
    with pytest.raises(ValueError):
        Pedido(100).enviar()

def test_no_pagar_dos_veces():
    p = Pedido(100)
    p.pagar()
    with pytest.raises(ValueError):
        p.pagar()
