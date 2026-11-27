# Reutiliza las clases de la sección anterior
class MediadorEspia(Mediador):
    def __init__(self):
        self.avisos = []

    def notificar(self, emisor, evento):
        self.avisos.append(evento)

espia = MediadorEspia()
casilla = Casilla(espia)
casilla.marcar(True)
assert espia.avisos == ["cambio"]  # el colega avisa y nada más

form = MediadorFormulario()
for marcada, texto, esperado in [
    (False, "", False),
    (True, "", False),
    (False, "a@b.c", False),
    (True, "a@b.c", True),
]:
    form.casilla.marcar(marcada)
    form.correo.escribir(texto)
    assert form.boton.activo == esperado
print("OK")  # OK
