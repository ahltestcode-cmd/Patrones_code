import pytest

from facturas import SalidaMemoria, crear_gestor

def test_total_vip_y_mensaje():
    salida = SalidaMemoria()
    total = crear_gestor(salida).procesar([(50, 2)], "vip")
    assert total == 90.0
    assert salida.mensajes == ["Total: 90.00"]

def test_cliente_desconocido():
    with pytest.raises(ValueError):
        crear_gestor(SalidaMemoria()).procesar([(10, 1)], "otro")
