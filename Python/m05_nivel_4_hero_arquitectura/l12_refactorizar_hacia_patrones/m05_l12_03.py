from abc import ABC, abstractmethod

class Descuento(ABC):
    @abstractmethod
    def aplicar(self, precio):
        ...

class SinDescuento(Descuento):
    def aplicar(self, precio):
        return precio

class DescuentoVip(Descuento):
    def aplicar(self, precio):
        return precio * 0.8

class DescuentoEmpleado(Descuento):
    def aplicar(self, precio):
        return precio * 0.5

_DESCUENTOS = {
    "normal": SinDescuento(),
    "vip": DescuentoVip(),
    "empleado": DescuentoEmpleado(),
}

def precio_final(precio, tipo):
    if tipo not in _DESCUENTOS:
        raise ValueError(f"Tipo desconocido: {tipo}")
    return _DESCUENTOS[tipo].aplicar(precio)

if __name__ == "__main__":
    print(precio_final(100, "empleado"))  # 50.0
