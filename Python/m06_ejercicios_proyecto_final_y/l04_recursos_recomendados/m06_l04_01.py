# Ficha de recurso: se puede guardar en un diccionario o en un archivo de notas.
ficha = {
    "recurso": "Head First Design Patterns",
    "etapa": 1,
    "problema_antes_que_solucion": True,
    "menciona_costes": True,
    "codigo_ejecutable": False,
    "decision": "Leer capitulos de Strategy y Observer; traducir ejemplos",
}

puntos = sum(
    ficha[k] for k in ("problema_antes_que_solucion", "menciona_costes", "codigo_ejecutable")
)
print(ficha["recurso"], "->", puntos, "de 3")
# Salida: Head First Design Patterns -> 2 de 3
