class GestorFacturas:
    def procesar(self, lineas, tipo_cliente):
        total = sum(precio * cantidad for precio, cantidad in lineas)
        if tipo_cliente == "vip":
            total = total * 0.90
        elif tipo_cliente == "empleado":
            total = total * 0.80
        elif tipo_cliente == "normal":
            pass
        else:
            raise ValueError("Tipo de cliente desconocido")
        print(f"Total: {total:.2f}")
        return total
