from notificaciones.canales import CreadorCorreo, CreadorSms
from notificaciones.formatos import FormatoHtml, FormatoPlano
from notificaciones.mensaje import MensajeBuilder
from notificaciones.observadores import ContadorEnvios, RegistroAuditoria
from notificaciones.servicio import ServicioNotificaciones

def main():
    mensaje = (MensajeBuilder()
               .con_asunto("Pedido enviado")
               .con_cuerpo("Tu pedido 42 va en camino")
               .con_correo("ana@example.com")
               .con_telefono("600123456")
               .con_prioridad("alta")
               .construir())

    auditoria = RegistroAuditoria()
    contador = ContadorEnvios()

    creador = CreadorCorreo(FormatoPlano())
    correo = ServicioNotificaciones(creador)
    correo.suscribir(auditoria)
    correo.suscribir(contador)
    print(correo.enviar(mensaje))

    creador.cambiar_formato(FormatoHtml())
    print(correo.enviar(mensaje))

    sms = ServicioNotificaciones(CreadorSms())
    sms.suscribir(auditoria)
    sms.suscribir(contador)
    print(sms.enviar(mensaje))

    print(f"Envios: {contador.total}")
    print(f"Auditoria: {len(auditoria.lineas)}")

if __name__ == "__main__":
    main()
