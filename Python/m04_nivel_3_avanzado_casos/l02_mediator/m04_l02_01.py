class Casilla:
    def __init__(self):
        self.marcada = False
        self.boton = None  # referencia directa al botón

    def marcar(self, valor):
        self.marcada = valor
        self.boton.actualizar()  # la casilla conoce al botón

class Correo:
    def __init__(self):
        self.texto = ""
        self.boton = None

    def escribir(self, texto):
        self.texto = texto
        self.boton.actualizar()

class Boton:
    def __init__(self, casilla, correo):
        self.casilla = casilla
        self.correo = correo
        self.activo = False

    def actualizar(self):
        self.activo = self.casilla.marcada and self.correo.texto != ""

casilla, correo = Casilla(), Correo()
boton = Boton(casilla, correo)
casilla.boton = boton
correo.boton = boton
casilla.marcar(True)
correo.escribir("ana@mail.com")
print(boton.activo)  # True
