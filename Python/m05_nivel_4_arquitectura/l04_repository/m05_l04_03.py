class ServicioTareas:
    def __init__(self, repositorio):
        self._repo = repositorio

    def crear(self, id, titulo):
        if not titulo:
            raise ValueError("El título es obligatorio")
        self._repo.agregar(Tarea(id, titulo))

    def completar(self, id):
        tarea = self._repo.obtener(id)
        if tarea is None:
            raise KeyError(f"No existe la tarea {id}")
        tarea.hecha = True

    def pendientes(self):
        return [t for t in self._repo.listar() if not t.hecha]

servicio = ServicioTareas(RepositorioMemoria())
servicio.crear(1, "Estudiar")
servicio.crear(2, "Practicar")
servicio.completar(1)
print([t.titulo for t in servicio.pendientes()])  # ['Practicar']
