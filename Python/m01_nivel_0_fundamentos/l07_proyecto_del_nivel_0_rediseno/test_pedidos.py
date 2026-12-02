import pytest

from pedidos import (Descuento, DescuentoCliente, DescuentoVolumen,
                     GeneradorRecibo, LineaPedido, PagoEfectivo, Pedido,
                     SalidaMemoria, ServicioPedidos, SinDescuento)

def pedido_ejemplo():
    p = Pedido()
    p.agregar(LineaPedido("Libro", 30, 3))
    p.agregar(LineaPedido("Cuaderno", 5, 4))
    return p

def test_linea_invalida():
    with pytest.raises(ValueError):
        LineaPedido("X", 10, 0)
    with pytest.raises(ValueError):
        LineaPedido("X", -1, 1)

def test_subtotal():
    assert pedido_ejemplo().subtotal == 110

def test_descuentos():
    assert SinDescuento().aplicar(110) == 110
    assert DescuentoCliente().aplicar(100) == pytest.approx(90)
    assert DescuentoVolumen().aplicar(110) == 90
    assert DescuentoVolumen().aplicar(50) == 50

def test_servicio_con_salida_en_memoria():
    salida = SalidaMemoria()
    servicio = ServicioPedidos(DescuentoVolumen(), PagoEfectivo(),
                               GeneradorRecibo(), salida)
    total = servicio.procesar(pedido_ejemplo())
    assert total == 90
    assert salida.mensajes[0] == "Cobrado en efectivo: 90.00"
    assert "Total: 90.00" in salida.mensajes[1]

def test_extension_sin_tocar_el_servicio():
    class DescuentoMitad(Descuento):
        def aplicar(self, subtotal):
            return subtotal / 2

    salida = SalidaMemoria()
    servicio = ServicioPedidos(DescuentoMitad(), PagoEfectivo(),
                               GeneradorRecibo(), salida)
    assert servicio.procesar(pedido_ejemplo()) == 55
