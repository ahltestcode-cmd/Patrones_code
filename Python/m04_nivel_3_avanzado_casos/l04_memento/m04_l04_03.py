class Historial:
    def __init__(self, editor):
        self._editor = editor
        self._mementos = []

    def guardar(self):
        self._mementos.append(self._editor.guardar())

    def deshacer(self):
        if self._mementos:
            self._editor.restaurar(self._mementos.pop())

editor = Editor()
historial = Historial(editor)

historial.guardar()          # estado vacío
editor.escribir("Uno")
historial.guardar()          # estado 'Uno'
editor.escribir(" Dos")
print(editor)                # 'Uno Dos' (cursor 7)

historial.deshacer()
print(editor)                # 'Uno' (cursor 3)
historial.deshacer()
print(editor)                # '' (cursor 0)
historial.deshacer()         # pila vacía: no hace nada
print(editor)                # '' (cursor 0)
