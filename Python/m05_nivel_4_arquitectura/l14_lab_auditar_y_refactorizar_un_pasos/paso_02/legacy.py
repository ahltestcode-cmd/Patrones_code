from descuentos import politicas_por_defecto

class Registro:
    _instancia = None

    def __init__(self):
        self.pedidos = []
        self.mensajes = []

    @staticmethod
    def obtener():
        if Registro._instancia is None:
            Registro._instancia = Registro()
        return Registro._instancia

class GestorTienda:
    def __init__(self):
        self._politicas = politicas_por_defecto()

    def procesar(self, cliente, importe):
        if importe <= 0:
            raise ValueError("importe invalido")
        politica = self._politicas.get(cliente)
        if politica is None:
            raise ValueError("cliente desconocido")
        total = round(importe * (1 - politica.descuento(importe)), 2)
        registro = Registro.obtener()
        registro.pedidos.append((cliente, total))
        registro.mensajes.append(f"Pedido de {cliente}: {total:.2f}")
        return total
