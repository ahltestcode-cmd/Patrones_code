class SensorFahrenheit:  # clase ajena
    def leer_f(self):
        return 212.0

class Adaptador:  # Adapter: cumple el contrato que el cliente espera
    def __init__(self, sensor):
        self.sensor = sensor

    def celsius(self):  # contrato esperado
        return (self.sensor.leer_f() - 32) * 5 / 9

print(Adaptador(SensorFahrenheit()).celsius())  # 100.0

class Audio:
    def activar(self):
        print("Audio listo")

class Pantalla:
    def activar(self):
        print("Pantalla lista")

class Cine:  # Facade: interfaz nueva que simplifica varias clases
    def __init__(self, audio, pantalla):
        self.audio = audio
        self.pantalla = pantalla

    def ver_pelicula(self):
        self.audio.activar()
        self.pantalla.activar()

Cine(Audio(), Pantalla()).ver_pelicula()
# Audio listo
# Pantalla lista
