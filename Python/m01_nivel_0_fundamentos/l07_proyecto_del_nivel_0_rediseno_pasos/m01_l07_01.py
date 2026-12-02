class GestorPedidos:
    def procesar(self, lineas, descuento, pago):
        total = 0
        for nombre, precio, cantidad in lineas:
            total += precio * cantidad
        if descuento == "ninguno":
            pass
        elif descuento == "cliente":
            total = total * 0.9
        elif descuento == "volumen":
            if total > 100:
                total = total - 20
        if pago == "tarjeta":
            print("Cobrando con tarjeta", total)
        elif pago == "efectivo":
            print("Cobrando en efectivo", total)
        print("Recibo: total", total)
        return total
