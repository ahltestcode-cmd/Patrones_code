from abc import ABC, abstractmethod

class Precios(ABC):
    @abstractmethod
    def precio(self, producto): ...

class ServicioPrecios(Precios):
    def __init__(self):
        self.llamadas = 0

    def precio(self, producto):
        self.llamadas += 1
        return {"pan": 1.2, "leche": 0.9}[producto]

class ProxyCachePrecios(Precios):
    def __init__(self, real):
        self._real = real
        self._cache = {}

    def precio(self, producto):
        if producto not in self._cache:
            self._cache[producto] = self._real.precio(producto)
        return self._cache[producto]

real = ServicioPrecios()
proxy = ProxyCachePrecios(real)
print(proxy.precio("pan"))    # 1.2
print(proxy.precio("pan"))    # 1.2 (desde la caché)
print(proxy.precio("leche"))  # 0.9
print(real.llamadas)          # 2, no 3
