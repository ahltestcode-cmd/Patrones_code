def probar_servicio():
    servicio = ServicioTareas(RepositorioMemoria())
    t = servicio.crear("  Escribir  ")
    assert t.titulo == "Escribir"
    servicio.completar(t.id)
    assert servicio.pendientes() == []

    try:
        servicio.crear("   ")
        assert False, "Debía fallar"
    except ValueError:
        pass

    try:
        servicio.completar(99)
        assert False, "Debía fallar"
    except KeyError:
        pass
    print("Servicio OK")

probar_servicio()  # Servicio OK
