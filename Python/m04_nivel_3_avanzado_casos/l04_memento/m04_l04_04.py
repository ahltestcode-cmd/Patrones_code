# Reutiliza Editor e Historial de las secciones anteriores
editor = Editor()
editor.escribir("abc")
punto = editor.guardar()
editor.escribir("def")
editor.restaurar(punto)
assert str(editor) == "'abc' (cursor 3)"

# El memento no cambia aunque el editor siga cambiando
editor.escribir("xyz")
editor.restaurar(punto)
assert str(editor) == "'abc' (cursor 3)"

# Deshacer con historial vacío no falla
Historial(Editor()).deshacer()
print("Pruebas OK")  # Pruebas OK
