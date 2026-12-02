from abc import ABC, abstractmethod

class Trabaja(ABC):
    @abstractmethod
    def trabajar(self): ...

class Come(ABC):
    @abstractmethod
    def comer(self): ...

class Robot(Trabaja):
    def trabajar(self):
        return "trabajando"

class Persona(Trabaja, Come):
    def trabajar(self):
        return "trabajando"
    def comer(self):
        return "comiendo"

print(Robot().trabajar())   # trabajando
print(Persona().comer())    # comiendo
