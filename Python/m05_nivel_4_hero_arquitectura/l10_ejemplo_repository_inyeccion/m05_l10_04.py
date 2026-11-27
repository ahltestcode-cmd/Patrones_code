class ServicioTareas:
    def __init__(self, repositorio: RepositorioTareas):
        self._repo = repositorio

    def crear(self, titulo):
        if not titulo.strip():
            raise ValueError("El título no puede estar vacío")
        return self._repo.agregar(titulo.strip())

    def completar(self, id):
        tarea = self._repo.obtener(id)
        if tarea is None:
            raise KeyError(f"No existe la tarea {id}")
        tarea.completada = True
        self._repo.guardar(tarea)

    def pendientes(self):
        return [t for t in self._repo.listar() if not t.completada]
