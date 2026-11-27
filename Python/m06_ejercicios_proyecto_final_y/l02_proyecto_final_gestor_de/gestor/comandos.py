class ComandoCrear:
    def __init__(self, repositorio, publicador, tarea):
        self._repo = repositorio
        self._bus = publicador
        self._tarea = tarea

    def ejecutar(self):
        self._repo.guardar(self._tarea)
        self._bus.publicar(f"Creada: {self._tarea.titulo}")

    def deshacer(self):
        self._repo.eliminar(self._tarea.id)
        self._bus.publicar(f"Deshecha creación: {self._tarea.titulo}")

class ComandoAvanzar:
    def __init__(self, repositorio, publicador, id_tarea, accion):
        self._repo = repositorio
        self._bus = publicador
        self._id = id_tarea
        self._accion = accion
        self._antes = None

    def ejecutar(self):
        tarea = self._repo.obtener(self._id)
        if tarea is None:
            raise KeyError(self._id)
        self._antes = tarea.estado
        getattr(tarea, self._accion)()
        self._repo.guardar(tarea)
        self._bus.publicar(f"{tarea.titulo}: {self._antes.nombre} -> {tarea.estado.nombre}")

    def deshacer(self):
        tarea = self._repo.obtener(self._id)
        tarea.estado = self._antes
        self._repo.guardar(tarea)
        self._bus.publicar(f"Revertida: {tarea.titulo} vuelve a {self._antes.nombre}")
