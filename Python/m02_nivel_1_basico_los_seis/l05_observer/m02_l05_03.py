class Espia(Observador):
    def __init__(self):
        self.recibidos = []

    def actualizar(self, temperatura: float) -> None:
        self.recibidos.append(temperatura)

estacion = Estacion()
a, b = Espia(), Espia()
estacion.suscribir(a)
estacion.suscribir(b)

estacion.medir(10)
estacion.medir(25)
assert a.recibidos == [10, 25]
assert b.recibidos == [10, 25]   # todos reciben el aviso

estacion.cancelar(b)
estacion.medir(40)
assert a.recibidos == [10, 25, 40]
assert b.recibidos == [10, 25]   # b ya no recibe
print("OK")  # OK
