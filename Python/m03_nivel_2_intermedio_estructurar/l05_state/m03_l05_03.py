def probar():
    r = Reproductor()
    assert isinstance(r.estado, Parado)

    r.play()
    assert isinstance(r.estado, Reproduciendo)

    r.pausa()
    assert isinstance(r.estado, EnPausa)

    r.play()
    assert isinstance(r.estado, Reproduciendo)

    r.parar()
    assert isinstance(r.estado, Parado)

    r.pausa()  # acción inválida: no cambia nada
    assert isinstance(r.estado, Parado)
    print("Todas las pruebas pasan")

probar()  # Todas las pruebas pasan
