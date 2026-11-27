class SinDescuento:
    def aplicar(self, precio):
        return precio

class DescuentoVip:
    def aplicar(self, precio):
        return precio * 0.90

class DescuentoEmpleado:
    def aplicar(self, precio):
        return precio * 0.70

def precio_final(precio, descuento):
    # No sabe qué descuento es: solo llama a aplicar()
    return descuento.aplicar(precio)

print(precio_final(100, DescuentoVip()))       # 90.0
print(precio_final(100, DescuentoEmpleado()))  # 70.0
