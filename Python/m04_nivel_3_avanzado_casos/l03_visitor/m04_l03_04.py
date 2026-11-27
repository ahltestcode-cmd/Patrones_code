def probar():
    vacia = Carpeta("vacia")
    assert vacia.aceptar(TamanoVisitante()) == 0
    anidada = Carpeta("a", [Carpeta("b", [Archivo("x", 3)]), Archivo("y", 4)])
    assert anidada.aceptar(TamanoVisitante()) == 7
    listado = ListadoVisitante()
    Archivo("solo", 1).aceptar(listado)
    assert listado.lineas == ["solo"]
    print("OK")  # OK

if __name__ == "__main__":
    probar()
