class _Memento:
    def __init__(self, lineas):
        self._lineas = lineas

class Editor:
    def __init__(self):
        self._lineas = []

    def escribir(self, linea):
        self._lineas.append(linea)

    @property
    def texto(self):
        return " ".join(self._lineas)

    def guardar(self):
        return _Memento(list(self._lineas))

    def restaurar(self, memento):
        self._lineas = list(memento._lineas)

class Historial:
    def __init__(self, editor):
        self._editor = editor
        self._pila = []

    def guardar(self):
        self._pila.append(self._editor.guardar())

    def deshacer(self):
        if not self._pila:
            return False
        self._editor.restaurar(self._pila.pop())
        return True
