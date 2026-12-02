class Pedido:
    def __init__(self, base, cliente="normal"):
        self.base = base
        self.cliente = cliente
        self.estado = "nuevo"

    def extras(self):
        return 0

    def total(self):
        bruto = self.base + self.extras()
        if self.cliente == "vip":
            return bruto * 0.9
        elif self.cliente == "empleado":
            return bruto * 0.8
        return bruto

    def pagar(self):
        if self.estado == "nuevo":
            self.estado = "pagado"
        else:
            raise ValueError("No se puede pagar en estado " + self.estado)

    def enviar(self):
        if self.estado == "pagado":
            self.estado = "enviado"
        else:
            raise ValueError("No se puede enviar en estado " + self.estado)

class PedidoRegalo(Pedido):
    def extras(self):
        return 3

class PedidoExpress(Pedido):
    def extras(self):
        return 5

class PedidoRegaloExpress(Pedido):
    def extras(self):
        return 8
