class ServicioCorreo:
    def enviar(self, destino, texto):
        print(f"Correo a {destino}: {texto}")

class Pedido:
    def __init__(self, cliente):
        self.cliente = cliente
        self.correo = ServicioCorreo()  # crea la clase concreta

    def confirmar(self):
        self.correo.enviar(self.cliente, "Pedido confirmado")

Pedido("ana@mail.com").confirmar()
# Salida: Correo a ana@mail.com: Pedido confirmado
