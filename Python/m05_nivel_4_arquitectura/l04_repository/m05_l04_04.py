def probar():
    servicio = ServicioTareas(RepositorioMemoria())
    servicio.crear(1, "A")
    servicio.completar(1)
    assert servicio.pendientes() == []

    try:
        servicio.crear(2, "")
    except ValueError:
        pass
    else:
        raise AssertionError("debía fallar")

    try:
        servicio.completar(99)
    except KeyError:
        pass
    else:
        raise AssertionError("debía fallar")
    print("OK")  # OK

probar()
