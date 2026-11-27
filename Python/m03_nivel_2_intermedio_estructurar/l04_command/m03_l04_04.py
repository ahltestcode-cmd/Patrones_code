from abc import ABC, abstractmethod

class Editor:
    def __init__(self):
        self.texto = ""

class Command(ABC):
    @abstractmethod
    def execute(self) -> None: ...

    @abstractmethod
    def undo(self) -> None: ...

class EscribirCommand(Command):
    def __init__(self, editor: Editor, fragmento: str):
        self._editor = editor
        self._fragmento = fragmento

    def execute(self) -> None:
        self._editor.texto += self._fragmento

    def undo(self) -> None:
        n = len(self._fragmento)
        self._editor.texto = self._editor.texto[:-n]

class Historial:  # Invoker
    def __init__(self):
        self._deshacer: list[Command] = []
        self._rehacer: list[Command] = []

    def ejecutar(self, cmd: Command) -> None:
        cmd.execute()
        self._deshacer.append(cmd)
        self._rehacer.clear()

    def deshacer(self) -> bool:
        if not self._deshacer:
            return False
        cmd = self._deshacer.pop()
        cmd.undo()
        self._rehacer.append(cmd)
        return True

    def rehacer(self) -> bool:
        if not self._rehacer:
            return False
        cmd = self._rehacer.pop()
        cmd.execute()
        self._deshacer.append(cmd)
        return True

editor = Editor()
h = Historial()
h.ejecutar(EscribirCommand(editor, "Hola"))
h.ejecutar(EscribirCommand(editor, " mundo"))
print(editor.texto)  # Hola mundo
h.deshacer()
print(editor.texto)  # Hola
h.rehacer()
print(editor.texto)  # Hola mundo
h.deshacer()
h.ejecutar(EscribirCommand(editor, "!"))
print(editor.texto)  # Hola!
print(h.rehacer())   # False (al ejecutar algo nuevo, rehacer se vació)
