from abc import ABC, abstractmethod

class Editor:  # Receiver
    def __init__(self):
        self.texto = ""

class Command(ABC):
    @abstractmethod
    def execute(self) -> None: ...

class EscribirCommand(Command):
    def __init__(self, editor: Editor, fragmento: str):
        self._editor = editor
        self._fragmento = fragmento

    def execute(self) -> None:
        self._editor.texto += self._fragmento

editor = Editor()
cmd = EscribirCommand(editor, "Hola")
print(repr(editor.texto))  # '' (el comando existe, pero aún no se ejecutó)
cmd.execute()
print(editor.texto)        # Hola
