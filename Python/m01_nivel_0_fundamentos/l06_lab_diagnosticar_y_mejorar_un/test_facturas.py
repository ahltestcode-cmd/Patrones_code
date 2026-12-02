import pytest

from facturas import CalculadoraTotal, Descuento, GestorFacturas, SalidaMemoria, crear_gestor

def test_total_vip_y_mensaje():
    salida = SalidaMemoria()
    total = crear_gestor(salida).procesar([(50, 2)], "vip")
    assert total == 90.0
    assert salida.mensajes == ["Total: 90.00"]

def test_cliente_desconocido():
    with pytest.raises(ValueError):
        crear_gestor(SalidaMemoria()).procesar([(10, 1)], "otro")

def test_nuevo_descuento_sin_editar_codigo_existente():
    class DescuentoBlackFriday(Descuento):
        def aplicar(self, total):
            return total * 0.70

    gestor = GestorFacturas(
        CalculadoraTotal({"bf": DescuentoBlackFriday()}), SalidaMemoria()
    )
    assert gestor.procesar([(100, 1)], "bf") == pytest.approx(70.0)
