class Habitacion:
    def __init__(self, nombre):
        self.nombre = nombre

class Casa:
    def __init__(self):
        # composición: la casa CREA sus habitaciones
        self.habitaciones = [Habitacion("Salón"), Habitacion("Cocina")]

casa = Casa()
print([h.nombre for h in casa.habitaciones])  # ['Salón', 'Cocina']
