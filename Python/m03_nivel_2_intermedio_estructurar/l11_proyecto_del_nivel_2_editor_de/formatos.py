from documento import Nodo

class Formato(Nodo):
    def __init__(self, nodo):
        self._nodo = nodo

    def contar(self):
        return self._nodo.contar()

class Negrita(Formato):
    def render(self):
        return "**" + self._nodo.render() + "**"

class Cursiva(Formato):
    def render(self):
        return "_" + self._nodo.render() + "_"
