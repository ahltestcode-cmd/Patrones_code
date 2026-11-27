class Editor:
    def __init__(self):
        self._texto = ""
        self._cursor = 0

    def escribir(self, s):
        self._texto += s
        self._cursor = len(self._texto)

editor = Editor()
editor.escribir("Hola")
# Copia 'a mano' accediendo a campos privados: mala idea
copia = (editor._texto, editor._cursor)
editor.escribir(" mundo")
editor._texto, editor._cursor = copia
print(editor._texto)  # Hola
