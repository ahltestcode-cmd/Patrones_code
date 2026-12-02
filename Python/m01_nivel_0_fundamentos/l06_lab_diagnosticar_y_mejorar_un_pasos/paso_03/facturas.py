from abc import ABC, abstractmethod

class Descuento(ABC):
    @abstractmethod
    def aplicar(self, total):
        ...

class SinDescuento(Descuento):
    def aplicar(self, total):
        return total

class DescuentoVip(Descuento):
    def aplicar(self, total):
        return total * 0.90

class DescuentoEmpleado(Descuento):
    def aplicar(self, total):
        return total * 0.80

DESCUENTOS = {
    "normal": SinDescuento(),
    "vip": DescuentoVip(),
    "empleado": DescuentoEmpleado(),
}

class GestorFacturas:
    def procesar(self, lineas, tipo_cliente):
        if tipo_cliente not in DESCUENTOS:
            raise ValueError("Tipo de cliente desconocido")
        total = sum(precio * cantidad for precio, cantidad in lineas)
        total = DESCUENTOS[tipo_cliente].aplicar(total)
        print(f"Total: {total:.2f}")
        return total
