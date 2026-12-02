import pytest
from descuentos import DescuentoEmpleado, DescuentoEstandar, DescuentoVip
from legacy import GestorTienda, Registro

@pytest.fixture(autouse=True)
def reiniciar_registro():
    Registro._instancia = None
    yield
    Registro._instancia = None

@pytest.mark.parametrize("cliente, importe, esperado", [
    ("vip", 50, 40.0),
    ("vip", 100, 80.0),
    ("vip", 200, 150.0),
    ("estandar", 100, 100.0),
    ("estandar", 200, 190.0),
    ("empleado", 100, 70.0),
])
def test_total_con_descuento(cliente, importe, esperado):
    assert GestorTienda().procesar(cliente, importe) == esperado

def test_importe_invalido():
    with pytest.raises(ValueError, match="importe invalido"):
        GestorTienda().procesar("vip", 0)

def test_cliente_desconocido():
    with pytest.raises(ValueError, match="cliente desconocido"):
        GestorTienda().procesar("raro", 10)

def test_importe_invalido_tiene_prioridad():
    with pytest.raises(ValueError, match="importe invalido"):
        GestorTienda().procesar("raro", -5)

def test_guarda_pedido_y_mensaje():
    GestorTienda().procesar("vip", 200)
    registro = Registro.obtener()
    assert registro.pedidos == [("vip", 150.0)]
    assert registro.mensajes == ["Pedido de vip: 150.00"]

def test_politica_vip_cambia_por_encima_de_100():
    assert DescuentoVip().descuento(100) == 0.20
    assert DescuentoVip().descuento(100.01) == 0.25

def test_politica_estandar_desde_200():
    assert DescuentoEstandar().descuento(199.99) == 0.0
    assert DescuentoEstandar().descuento(200) == 0.05

def test_politica_empleado_fija():
    assert DescuentoEmpleado().descuento(1) == 0.30
