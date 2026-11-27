class Configuracion:
    def __init__(self):
        self.idioma = "es"

a = Configuracion()
b = Configuracion()
a.idioma = "en"
print(b.idioma)   # es  -> b no se entera del cambio
print(a is b)     # False
