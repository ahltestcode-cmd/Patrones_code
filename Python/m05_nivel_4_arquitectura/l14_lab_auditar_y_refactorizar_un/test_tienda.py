import pytest
from descuentos import (DescuentoEmpleado, DescuentoEstandar, DescuentoVip,
                        PoliticaDescuento, politicas_por_defecto)
from memoria import NotificadorMemoria, RepositorioMemoria
from servicio import ServicioPedidos

def montar():
    repo = RepositorioMemoria()
    notif = NotificadorMemoria()
    return ServicioPedidos(politicas_por_defecto(), repo, notif), repo, notif

@pytest.mark.parametrize("cliente, importe, esperado", [
    ("vip", 50, 40.0),
    ("vip", 100, 80.0),
    ("vip", 200, 150.0),
    ("estandar", 100, 100.0),
    ("estandar", 200, 190.0),
    ("empleado", 100, 70.0),
])
def test_total_con_descuento(cliente, importe, esperado):
    servicio, _, _ = montar()
    assert servicio.procesar(cliente, importe) == esperado

def test_importe_invalido():
    servicio, _, _ = montar()
    with pytest.raises(ValueError, match="importe invalido"):
        servicio.procesar("vip", 0)

def test_cliente_desconocido():
    servicio, _, _ = montar()
    with pytest.raises(ValueError, match="cliente desconocido"):
        servicio.procesar("raro", 10)

def test_importe_invalido_tiene_prioridad():
    servicio, _, _ = montar()
    with pytest.raises(ValueError, match="importe invalido"):
        servicio.procesar("raro", -5)

def test_guarda_pedido_y_mensaje():
    servicio, repo, notif = montar()
    servicio.procesar("vip", 200)
    assert repo.listar() == [("vip", 150.0)]
    assert notif.mensajes == ["Pedido de vip: 150.00"]

def test_politica_vip_cambia_por_encima_de_100():
    assert DescuentoVip().descuento(100) == 0.20
    assert DescuentoVip().descuento(100.01) == 0.25

def test_politica_estandar_desde_200():
    assert DescuentoEstandar().descuento(199.99) == 0.0
    assert DescuentoEstandar().descuento(200) == 0.05

def test_politica_empleado_fija():
    assert DescuentoEmpleado().descuento(1) == 0.30

class PoliticaFija(PoliticaDescuento):
    def descuento(self, importe):
        return 0.5

def test_servicio_usa_la_politica_inyectada():
    repo = RepositorioMemoria()
    notif = NotificadorMemoria()
    servicio = ServicioPedidos({"x": PoliticaFija()}, repo, notif)
    assert servicio.procesar("x", 10) == 5.0
    assert repo.listar() == [("x", 5.0)]
    assert notif.mensajes == ["Pedido de x: 5.00"]

def test_dos_servicios_no_comparten_estado():
    servicio_a, repo_a, _ = montar()
    _, repo_b, _ = montar()
    servicio_a.procesar("vip", 200)
    assert len(repo_a.listar()) == 1
    assert repo_b.listar() == []
