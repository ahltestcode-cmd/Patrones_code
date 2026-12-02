import pytest
from pedidos import Pedido, PedidoRegaloExpress

def test_total_normal():
    assert Pedido(100).total() == 100

def test_total_vip_regalo_express():
    assert PedidoRegaloExpress(100, "vip").total() == pytest.approx(97.2)

def test_total_empleado():
    assert Pedido(100, "empleado").total() == pytest.approx(80)

def test_flujo_pagar_enviar():
    p = Pedido(100)
    p.pagar()
    p.enviar()
    assert p.estado == "enviado"

def test_no_enviar_sin_pagar():
    with pytest.raises(ValueError):
        Pedido(100).enviar()
