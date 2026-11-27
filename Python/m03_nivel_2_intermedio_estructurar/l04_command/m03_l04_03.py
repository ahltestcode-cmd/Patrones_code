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

class BorrarCommand(Command):
    """Borra los últimos n caracteres y recuerda cuáles eran."""

    def __init__(self, editor: Editor, n: int):
        self._editor = editor
        self._n = n
        self._borrado = ""

    def execute(self) -> None:
        self._borrado = self._editor.texto[-self._n:]
        self._editor.texto = self._editor.texto[:-self._n]

    def undo(self) -> None:
        self._editor.texto += self._borrado

editor = Editor()
escribir = EscribirCommand(editor, "Hola mundo")
escribir.execute()
borrar = BorrarCommand(editor, 6)
borrar.execute()
print(editor.texto)  # Hola
borrar.undo()
print(editor.texto)  # Hola mundo
