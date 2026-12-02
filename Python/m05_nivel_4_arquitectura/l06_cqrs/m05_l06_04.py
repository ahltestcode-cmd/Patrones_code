def probar():
    repo = RepositorioMemoria()
    comandos = ManejadorComandos(repo)
    consultas = ManejadorConsultas(repo)

    # Escritura: efecto en el estado
    comandos.crear(CrearProducto(1, "lapiz", 1.5))
    assert repo.obtener(1).precio == 1.5

    # Escritura: regla de negocio
    try:
        comandos.crear(CrearProducto(2, "goma", -1))
        assert False, "debia fallar"
    except ValueError:
        pass
    assert repo.obtener(2) is None

    # Lectura: no cambia el estado
    antes = repo.listar()
    consultas.listar(ListarProductos())
    assert repo.listar() == antes

    # Lectura: filtro
    comandos.crear(CrearProducto(3, "mochila", 30.0))
    baratos = consultas.listar(ListarProductos(precio_maximo=10))
    assert [r.nombre for r in baratos] == ["lapiz"]
    print("Todas las pruebas pasan")  # Todas las pruebas pasan

probar()
