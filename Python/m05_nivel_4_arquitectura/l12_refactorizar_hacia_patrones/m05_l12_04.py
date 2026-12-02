class Pedido:
    def __init__(self, precio, descuento):
        self._precio = precio
        self._descuento = descuento

    def total(self):
        return self._descuento.aplicar(self._precio)

if __name__ == "__main__":
    print(Pedido(100, DescuentoVip()).total())  # 80.0
    print(Pedido(100, SinDescuento()).total())  # 100
