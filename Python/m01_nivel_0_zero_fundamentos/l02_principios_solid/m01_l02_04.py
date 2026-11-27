from abc import ABC, abstractmethod

class Tarifa(ABC):
    @abstractmethod
    def aplicar(self, precio): ...

class Normal(Tarifa):
    def aplicar(self, precio):
        return precio

class Vip(Tarifa):
    def aplicar(self, precio):
        return precio * 0.9

def cobrar(tarifa, precio):
    return tarifa.aplicar(precio)  # no cambia al añadir tarifas

print(cobrar(Vip(), 100))  # 90.0
