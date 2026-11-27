import pytest

from notificaciones.canales import CanalCorreo, CanalSms, CreadorCorreo, CreadorSms
from notificaciones.configuracion import Configuracion
from notificaciones.formatos import FormatoPlano
from notificaciones.mensaje import MensajeBuilder

def ejemplo():
    return (MensajeBuilder().con_asunto("Hola").con_cuerpo("Cuerpo")
            .con_correo("ana@example.com").con_telefono("600123456").construir())

def test_correo_usa_el_remitente_de_la_configuracion():
    config = Configuracion()
    original = config.remitente
    config.remitente = "ventas@tienda.example"
    try:
        texto = CreadorCorreo(FormatoPlano()).enviar(ejemplo())
    finally:
        config.remitente = original
    assert texto == "De ventas@tienda.example a ana@example.com: [NORMAL] Hola: Cuerpo"

def test_sms_recorta_el_cuerpo():
    m = MensajeBuilder().con_cuerpo("x" * 50).con_telefono("600").construir()
    assert CreadorSms().enviar(m) == "SMS a 600: " + "x" * 40

def test_correo_sin_direccion_falla():
    m = MensajeBuilder().con_cuerpo("hola").con_telefono("600").construir()
    with pytest.raises(ValueError):
        CreadorCorreo(FormatoPlano()).enviar(m)

def test_cada_creador_fabrica_su_canal():
    assert isinstance(CreadorCorreo(FormatoPlano()).crear_canal(), CanalCorreo)
    assert isinstance(CreadorSms().crear_canal(), CanalSms)
