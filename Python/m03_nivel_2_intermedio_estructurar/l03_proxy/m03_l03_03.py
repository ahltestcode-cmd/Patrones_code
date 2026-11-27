from abc import ABC, abstractmethod

class Documento(ABC):
    @abstractmethod
    def leer(self): ...
    @abstractmethod
    def borrar(self): ...

class DocumentoReal(Documento):
    def __init__(self):
        self.borrado = False

    def leer(self):
        return "contenido"

    def borrar(self):
        self.borrado = True

class ProxyProteccion(Documento):
    def __init__(self, real, rol):
        self._real = real
        self._rol = rol

    def leer(self):
        return self._real.leer()

    def borrar(self):
        if self._rol != "admin":
            raise PermissionError("Solo un admin puede borrar")
        self._real.borrar()

doc = DocumentoReal()
invitado = ProxyProteccion(doc, "invitado")
print(invitado.leer())  # contenido
try:
    invitado.borrar()
except PermissionError as e:
    print(e)            # Solo un admin puede borrar
print(doc.borrado)      # False
ProxyProteccion(doc, "admin").borrar()
print(doc.borrado)      # True
