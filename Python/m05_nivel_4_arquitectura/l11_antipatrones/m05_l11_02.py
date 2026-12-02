class Pedido:
    def __init__(self):
        self.lineas = []

    def agregar(self, nombre, precio):
        self.lineas.append((nombre, precio))

    def total(self):
        return sum(precio for _, precio in self.lineas)

class FormateadorRecibo:
    def formatear(self, pedido):
        texto = "\n".join(f"{n}: {p:.2f}" for n, p in pedido.lineas)
        return texto + f"\nTOTAL: {pedido.total():.2f}"

class ServicioPedidos:
    def __init__(self, formateador, notificador):
        self._formateador = formateador
        self._notificador = notificador

    def cerrar(self, pedido, correo):
        recibo = self._formateador.formatear(pedido)
        self._notificador(correo, recibo)
        return recibo

enviados = []
servicio = ServicioPedidos(FormateadorRecibo(), lambda c, r: enviados.append(c))
p = Pedido()
p.agregar("Libro", 12.5)
servicio.cerrar(p, "ana@correo.com")
print(enviados)  # ['ana@correo.com']
