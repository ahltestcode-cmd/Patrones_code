from facturas import GestorFacturas

def test_total_vip():
    assert GestorFacturas().procesar([(50, 2)], "vip") == 90.0
