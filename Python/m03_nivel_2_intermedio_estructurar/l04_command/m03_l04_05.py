# Reutiliza Editor, EscribirCommand e Historial de la sección anterior
editor = Editor()
h = Historial()
inicial = editor.texto

h.ejecutar(EscribirCommand(editor, "abc"))
assert editor.texto == "abc"
h.deshacer()
assert editor.texto == inicial
assert h.deshacer() is False  # nada más que deshacer
print("Pruebas OK")  # Pruebas OK
