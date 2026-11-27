from abc import ABC, abstractmethod

class Prototype(ABC):
    @abstractmethod
    def clonar(self):
        ...

class Enemigo(Prototype):
    def __init__(self, nombre, vida, ataque):
        self.nombre = nombre
        self.vida = vida
        self.ataque = ataque

    def clonar(self):
        return Enemigo(self.nombre, self.vida, self.ataque)

base = Enemigo("Orco", 100, 12)
otro = base.clonar()
otro.nombre = "Orco jefe"
otro.vida = 300

print(base.nombre, base.vida)   # Orco 100
print(otro.nombre, otro.vida)   # Orco jefe 300
print(base is otro)             # False
