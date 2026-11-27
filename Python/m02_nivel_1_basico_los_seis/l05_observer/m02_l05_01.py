class Pantalla:
    def mostrar(self, t):
        print(f"Pantalla: {t} grados")

class Alarma:
    def comprobar(self, t):
        if t > 30:
            print("Alarma: demasiado calor")

class Estacion:
    def __init__(self):
        self._pantalla = Pantalla()   # el emisor crea a los interesados
        self._alarma = Alarma()

    def medir(self, t):
        self._pantalla.mostrar(t)
        self._alarma.comprobar(t)

Estacion().medir(35)
# Pantalla: 35 grados
# Alarma: demasiado calor
