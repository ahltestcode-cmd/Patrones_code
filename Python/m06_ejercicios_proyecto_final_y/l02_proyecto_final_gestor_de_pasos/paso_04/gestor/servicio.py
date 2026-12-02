from gestor.dominio import PENDIENTE
from gestor.grupos import Grupo
from gestor.soporte import PorPrioridad

class ServicioTareas:
    def __init__(self, repositorio, publicador):
        self._repo = repositorio
        self._bus = publicador

    def crear(self, tarea):
        self._repo.guardar(tarea)
        self._bus.publicar(f"Creada: {tarea.titulo}")
        return tarea.id

    def _avanzar(self, id_tarea, accion):
        tarea = self._repo.obtener(id_tarea)
        if tarea is None:
            raise KeyError(id_tarea)
        antes = tarea.estado.nombre
        getattr(tarea, accion)()
        self._repo.guardar(tarea)
        self._bus.publicar(f"{tarea.titulo}: {antes} -> {tarea.estado.nombre}")

    def iniciar(self, id_tarea):
        self._avanzar(id_tarea, "iniciar")

    def completar(self, id_tarea):
        self._avanzar(id_tarea, "completar")

    def duplicar(self, id_tarea):
        original = self._repo.obtener(id_tarea)
        if original is None:
            raise KeyError(id_tarea)
        copia = original.clonar()
        copia.id = None
        copia.titulo += " (copia)"
        copia.estado = PENDIENTE
        return self.crear(copia)

    def listar(self, estrategia=None):
        estrategia = estrategia or PorPrioridad()
        return estrategia.ordenar(self._repo.listar())

    def agrupar(self, titulo, ids):
        tareas = []
        for id_tarea in ids:
            tarea = self._repo.obtener(id_tarea)
            if tarea is None:
                raise KeyError(id_tarea)
            tareas.append(tarea)
        return Grupo(titulo, tareas)
