from notificaciones.configuracion import Configuracion

def test_siempre_la_misma_instancia():
    assert Configuracion() is Configuracion()

def test_un_cambio_se_ve_desde_otro_acceso():
    config = Configuracion()
    original = config.remitente
    config.remitente = "otro@tienda.example"
    try:
        assert Configuracion().remitente == "otro@tienda.example"
    finally:
        config.remitente = original
