from pedidos.nucleo import DescuentoPorcentual, SinDescuento

def test_sin_descuento():
    assert SinDescuento().aplicar(10.0) == 10.0

def test_descuento_porcentual():
    assert DescuentoPorcentual(0.90).aplicar(10.0) == 9.0
