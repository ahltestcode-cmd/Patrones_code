from abc import ABC, abstractmethod

class PoliticaDescuento(ABC):
    @abstractmethod
    def descuento(self, importe):
        """Devuelve la fracción a descontar (0.2 significa 20 %)."""

class DescuentoVip(PoliticaDescuento):
    def descuento(self, importe):
        return 0.25 if importe > 100 else 0.20

class DescuentoEstandar(PoliticaDescuento):
    def descuento(self, importe):
        return 0.05 if importe >= 200 else 0.0

class DescuentoEmpleado(PoliticaDescuento):
    def descuento(self, importe):
        return 0.30

def politicas_por_defecto():
    return {
        "vip": DescuentoVip(),
        "estandar": DescuentoEstandar(),
        "empleado": DescuentoEmpleado(),
    }
