from arbol import Nodo
from historial import Editor, Historial
from validaciones import Registro, crear_cadena

print("Caso 1: validaciones")
cadena = crear_cadena()
registros = [
    Registro("Ana", "ana@correo.com", 30),
    Registro("", "x", 5),
    Registro("Ana", "ana.correo.com", 30),
    Registro("Ana", "ana@correo.com", 15),
]
for r in registros:
    print(cadena.validar(r) or "OK")

print("Caso 2: historial")
editor = Editor()
historial = Historial(editor)
historial.guardar()
editor.escribir("hola")
historial.guardar()
editor.escribir("mundo")
print(editor.texto)
historial.deshacer()
print(editor.texto)

print("Caso 3: árbol")
raiz = Nodo("docs")
raiz.agregar(Nodo("a").agregar(Nodo("a1")).agregar(Nodo("a2"))).agregar(Nodo("b"))
print(", ".join(raiz))
print(", ".join(raiz.anchura()))
