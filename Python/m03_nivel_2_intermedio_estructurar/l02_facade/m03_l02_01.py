class Proyector:
    def encender(self):
        print("Proyector encendido")

class Sonido:
    def encender(self):
        print("Sonido encendido")

    def fijar_volumen(self, nivel):
        print(f"Volumen a {nivel}")

class Reproductor:
    def reproducir(self, titulo):
        print(f"Reproduciendo {titulo}")

# Cliente sin fachada: conoce tres clases y el orden de los pasos
proyector = Proyector()
sonido = Sonido()
reproductor = Reproductor()

proyector.encender()      # Proyector encendido
sonido.encender()         # Sonido encendido
sonido.fijar_volumen(5)   # Volumen a 5
reproductor.reproducir("Matrix")  # Reproduciendo Matrix
