from abc import ABC, abstractmethod

class Comando(ABC):
    @abstractmethod
    def ejecutar(self):
        ...

    @abstractmethod
    def deshacer(self):
        ...

class AgregarNodo(Comando):
    def __init__(self, seccion, nodo):
        self._seccion = seccion
        self._nodo = nodo

    def ejecutar(self):
        self._seccion.agregar(self._nodo)

    def deshacer(self):
        self._seccion.quitar(self._nodo)

class AplicarFormato(Comando):
    def __init__(self, seccion, indice, fabrica):
        self._seccion = seccion
        self._indice = indice
        self._fabrica = fabrica
        self._anterior = None

    def ejecutar(self):
        self._anterior = self._seccion.obtener(self._indice)
        self._seccion.reemplazar(self._indice, self._fabrica(self._anterior))

    def deshacer(self):
        self._seccion.reemplazar(self._indice, self._anterior)

class Historial:
    def __init__(self):
        self._por_deshacer = []
        self._por_rehacer = []

    def ejecutar(self, comando):
        comando.ejecutar()
        self._por_deshacer.append(comando)
        self._por_rehacer.clear()

    def deshacer(self):
        if not self._por_deshacer:
            return False
        comando = self._por_deshacer.pop()
        comando.deshacer()
        self._por_rehacer.append(comando)
        return True

    def rehacer(self):
        if not self._por_rehacer:
            return False
        comando = self._por_rehacer.pop()
        comando.ejecutar()
        self._por_deshacer.append(comando)
        return True
