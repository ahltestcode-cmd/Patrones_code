# Continúa con las clases Archivo y Carpeta de la sección anterior.
def probar():
    vacia = Carpeta("vacia")
    assert vacia.tamano() == 0

    a = Archivo("a", 10)
    assert a.tamano() == 10

    c = Carpeta("c").agregar(a).agregar(Carpeta("sub").agregar(Archivo("b", 5)))
    assert c.tamano() == 15

    c.quitar(a)
    assert c.tamano() == 5
    print("OK")  # OK

probar()
