class Editor:
    def __init__(self):
        self.texto = ""

editor = Editor()

# La "interfaz" modifica el texto directamente
editor.texto += "Hola"
editor.texto += " mundo"
print(editor.texto)  # Hola mundo
# ¿Cómo deshacemos " mundo"? No guardamos qué se hizo.
