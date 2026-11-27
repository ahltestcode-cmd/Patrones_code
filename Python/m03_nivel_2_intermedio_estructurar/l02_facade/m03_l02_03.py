class Registro:
    def __init__(self):
        self.llamadas = []

class ProyectorFalso:
    def __init__(self, registro):
        self._r = registro

    def encender(self):
        self._r.llamadas.append("proyector.encender")

class SonidoFalso:
    def __init__(self, registro):
        self._r = registro

    def encender(self):
        self._r.llamadas.append("sonido.encender")

    def fijar_volumen(self, nivel):
        self._r.llamadas.append(f"sonido.volumen={nivel}")

class ReproductorFalso:
    def __init__(self, registro):
        self._r = registro

    def reproducir(self, titulo):
        self._r.llamadas.append(f"reproducir:{titulo}")

class CineEnCasa:
    def __init__(self, proyector, sonido, reproductor):
        self._proyector = proyector
        self._sonido = sonido
        self._reproductor = reproductor

    def ver_pelicula(self, titulo):
        self._proyector.encender()
        self._sonido.encender()
        self._sonido.fijar_volumen(5)
        self._reproductor.reproducir(titulo)

reg = Registro()
cine = CineEnCasa(ProyectorFalso(reg), SonidoFalso(reg), ReproductorFalso(reg))
cine.ver_pelicula("Matrix")

esperado = [
    "proyector.encender",
    "sonido.encender",
    "sonido.volumen=5",
    "reproducir:Matrix",
]
assert reg.llamadas == esperado
print("OK: la fachada coordina el orden correcto")  # OK: la fachada coordina el orden correcto
