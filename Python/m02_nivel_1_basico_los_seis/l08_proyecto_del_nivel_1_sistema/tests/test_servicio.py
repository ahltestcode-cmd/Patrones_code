from notificaciones.canales import CreadorCorreo, CreadorSms
from notificaciones.formatos import FormatoHtml, FormatoPlano
from notificaciones.mensaje import MensajeBuilder
from notificaciones.observadores import ContadorEnvios, Observador, RegistroAuditoria
from notificaciones.servicio import ServicioNotificaciones

class Espia(Observador):
    def __init__(self):
        self.recibidos = []

    def actualizar(self, evento):
        self.recibidos.append(evento)

def ejemplo():
    return (MensajeBuilder().con_asunto("Hola").con_cuerpo("Cuerpo")
            .con_correo("ana@example.com").con_telefono("600123456").construir())

def test_los_observadores_reciben_el_resultado():
    servicio = ServicioNotificaciones(CreadorSms())
    espia, contador = Espia(), ContadorEnvios()
    servicio.suscribir(espia)
    servicio.suscribir(contador)
    resultado = servicio.enviar(ejemplo())
    assert espia.recibidos == [resultado]
    assert contador.total == 1

def test_tras_cancelar_ya_no_avisa():
    servicio = ServicioNotificaciones(CreadorSms())
    espia = Espia()
    servicio.suscribir(espia)
    servicio.enviar(ejemplo())
    servicio.cancelar(espia)
    servicio.enviar(ejemplo())
    assert len(espia.recibidos) == 1

def test_cambiar_el_formato_en_tiempo_de_ejecucion():
    creador = CreadorCorreo(FormatoPlano())
    servicio = ServicioNotificaciones(creador)
    plano = servicio.enviar(ejemplo())
    creador.cambiar_formato(FormatoHtml())
    html = servicio.enviar(ejemplo())
    assert "[NORMAL]" in plano and "<h1>" not in plano
    assert "<h1>Hola</h1>" in html

def test_el_registro_guarda_una_linea_por_envio():
    servicio = ServicioNotificaciones(CreadorSms())
    registro = RegistroAuditoria()
    servicio.suscribir(registro)
    servicio.enviar(ejemplo())
    servicio.enviar(ejemplo())
    assert registro.lineas == ["SMS a 600123456: Cuerpo"] * 2
