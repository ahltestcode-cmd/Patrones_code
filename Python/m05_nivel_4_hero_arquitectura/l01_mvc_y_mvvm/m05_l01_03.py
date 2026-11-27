class Espia:
    def __init__(self):
        self.recibidos = []

    def actualizar(self, modelo):
        self.recibidos.append(modelo.valor)

modelo = ModeloContador()   # el de la sección anterior
espia = Espia()
modelo.suscribir(espia)
for _ in range(5):
    modelo.incrementar()

assert espia.recibidos == [1, 2, 3]  # no avisa al tocar el límite
assert modelo.valor == 3
print("OK")  # OK
