class Cliente:
    def __init__(self, nombre):
        self.nombre = nombre

class Linea:
    def __init__(self, precio):
        self.precio = precio

class Descuento:
    def aplicar(self, total):
        return total

class DescuentoVip(Descuento):  # herencia
    def aplicar(self, total):
        return total * 0.9

class Pedido:
    def __init__(self, cliente):
        self.cliente = cliente  # asociación (llega de fuera)
        self.lineas = []

    def añadir(self, precio):
        self.lineas.append(Linea(precio))  # composición (se crea dentro)

    def total(self, descuento):  # dependencia (solo parámetro)
        return descuento.aplicar(sum(l.precio for l in self.lineas))

p = Pedido(Cliente("Ana"))
p.añadir(60)
p.añadir(40)
print(p.total(DescuentoVip()))  # 90.0
