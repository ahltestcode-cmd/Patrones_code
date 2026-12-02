class Pedido:
    def __init__(self, tipo, total):
        self.tipo = tipo
        self.total = total

    def cobrar(self):
        if self.tipo == "tarjeta":
            print(f"Tarjeta: {self.total}")
        elif self.tipo == "paypal":
            print(f"PayPal: {self.total}")

    def guardar(self):
        print("Guardado en base de datos")

Pedido("tarjeta", 50).cobrar()  # Tarjeta: 50
