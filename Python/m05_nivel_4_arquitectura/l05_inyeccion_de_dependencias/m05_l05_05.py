import datetime

class Saludador:
    def saludar(self, nombre):
        hora = datetime.datetime.now().hour
        momento = "Buenos días" if hora < 12 else "Buenas tardes"
        print(f"{momento}, {nombre}")
