class Editor:
    def __init__(self):
        self._texto = ""
        self._cursor = 0

    def escribir(self, s):
        self._texto += s
        self._cursor = len(self._texto)

    def guardar(self):
        return _Memento(self._texto, self._cursor)

    def restaurar(self, memento):
        self._texto = memento._texto
        self._cursor = memento._cursor

    def __str__(self):
        return f"'{self._texto}' (cursor {self._cursor})"

class _Memento:
    def __init__(self, texto, cursor):
        self._texto = texto
        self._cursor = cursor

editor = Editor()
editor.escribir("Hola")
punto = editor.guardar()
editor.escribir(" mundo")
print(editor)         # 'Hola mundo' (cursor 10)
editor.restaurar(punto)
print(editor)         # 'Hola' (cursor 4)
