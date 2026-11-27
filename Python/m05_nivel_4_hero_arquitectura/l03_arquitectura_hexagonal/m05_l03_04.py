class NotificadorEspia(Notificador):
    def __init__(self):
        self.mensajes = []

    def avisar(self, mensaje):
        self.mensajes.append(mensaje)

def probar_servicio():
    espia = NotificadorEspia()
    servicio = ServicioRegistro(RepositorioMemoria(), espia)

    servicio.ejecutar("luis@correo.com", "Luis")
    assert espia.mensajes == ["Bienvenido, Luis"]

    try:
        servicio.ejecutar("luis@correo.com", "Luis")
        assert False, "Debía fallar"
    except ValueError:
        pass
    assert len(espia.mensajes) == 1  # no avisó por el duplicado
    print("Pruebas OK")  # Salida: Pruebas OK

probar_servicio()
