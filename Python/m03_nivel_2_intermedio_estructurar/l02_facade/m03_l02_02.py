class Proyector:
    def encender(self):
        print("Proyector encendido")

    def apagar(self):
        print("Proyector apagado")

class Sonido:
    def encender(self):
        print("Sonido encendido")

    def fijar_volumen(self, nivel):
        print(f"Volumen a {nivel}")

    def apagar(self):
        print("Sonido apagado")

class Reproductor:
    def reproducir(self, titulo):
        print(f"Reproduciendo {titulo}")

    def detener(self):
        print("Reproductor detenido")

class CineEnCasa:  # Facade
    def __init__(self, proyector, sonido, reproductor):
        self._proyector = proyector
        self._sonido = sonido
        self._reproductor = reproductor

    def ver_pelicula(self, titulo):
        self._proyector.encender()
        self._sonido.encender()
        self._sonido.fijar_volumen(5)
        self._reproductor.reproducir(titulo)

    def terminar(self):
        self._reproductor.detener()
        self._sonido.apagar()
        self._proyector.apagar()

cine = CineEnCasa(Proyector(), Sonido(), Reproductor())
cine.ver_pelicula("Matrix")
# Proyector encendido
# Sonido encendido
# Volumen a 5
# Reproduciendo Matrix
cine.terminar()
# Reproductor detenido
# Sonido apagado
# Proyector apagado
