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

class Salida(ABC):
    @abstractmethod
    def escribir(self, texto):
        ...

class SalidaConsola(Salida):
    def escribir(self, texto):
        print(texto)

class SalidaMemoria(Salida):
    def __init__(self):
        self.mensajes = []

    def escribir(self, texto):
        self.mensajes.append(texto)

class CalculadoraTotal:
    def __init__(self, descuentos):
        self._descuentos = descuentos

    def calcular(self, lineas, tipo_cliente):
        if tipo_cliente not in self._descuentos:
            raise ValueError("Tipo de cliente desconocido")
        bruto = sum(precio * cantidad for precio, cantidad in lineas)
        return self._descuentos[tipo_cliente].aplicar(bruto)

class GestorFacturas:
    def __init__(self, calculadora, salida):
        self._calculadora = calculadora
        self._salida = salida

    def procesar(self, lineas, tipo_cliente):
        total = self._calculadora.calcular(lineas, tipo_cliente)
        self._salida.escribir(f"Total: {total:.2f}")
        return total

def crear_gestor(salida):
    descuentos = {
        "normal": SinDescuento(),
        "vip": DescuentoVip(),
        "empleado": DescuentoEmpleado(),
    }
    return GestorFacturas(CalculadoraTotal(descuentos), salida)

if __name__ == "__main__":
    crear_gestor(SalidaConsola()).procesar([(50, 2)], "vip")
