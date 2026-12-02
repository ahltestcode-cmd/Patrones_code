class Catalogo:
    def __init__(self):
        self._precios = {}

    # Mal: cambia el estado Y devuelve un dato calculado
    def subir_precio_y_listar(self, nombre, nuevo):
        self._precios[nombre] = nuevo
        return sorted(self._precios.items())

c = Catalogo()
print(c.subir_precio_y_listar("lapiz", 2.0))  # [('lapiz', 2.0)]
