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
    def procesar(self, cliente, importe):
        registro = Registro.obtener()
        if importe > 0:
            if cliente == "vip":
                if importe > 100:
                    descuento = 0.25
                else:
                    descuento = 0.20
            elif cliente == "estandar":
                if importe >= 200:
                    descuento = 0.05
                else:
                    descuento = 0.0
            elif cliente == "empleado":
                descuento = 0.30
            else:
                raise ValueError("cliente desconocido")
        else:
            raise ValueError("importe invalido")
        total = round(importe * (1 - descuento), 2)
        registro.pedidos.append((cliente, total))
        registro.mensajes.append(f"Pedido de {cliente}: {total:.2f}")
        return total
