from notificaciones.formatos import FormatoHtml, FormatoPlano
from notificaciones.mensaje import MensajeBuilder

def mensaje():
    return (MensajeBuilder().con_asunto("Pedido").con_cuerpo("Enviado")
            .con_correo("a@b.c").con_prioridad("alta").construir())

def test_formato_plano():
    assert FormatoPlano().dar_formato(mensaje()) == "[ALTA] Pedido: Enviado"

def test_formato_html():
    assert FormatoHtml().dar_formato(mensaje()) == "<h1>Pedido</h1><p>Enviado</p>"
