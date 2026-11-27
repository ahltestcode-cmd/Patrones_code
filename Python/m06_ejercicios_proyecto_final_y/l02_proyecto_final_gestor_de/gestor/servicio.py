from gestor.comandos import ComandoAvanzar, ComandoCrear
from gestor.dominio import PENDIENTE
from gestor.grupos import Grupo
from gestor.soporte import PorPrioridad

class ServicioTareas:
    def __init__(self, repositorio, publicador):
        self._repo = repositorio
        self._bus = publicador
        self._deshacer = []
        self._rehacer = []

    def _ejecutar(self, comando):
        comando.ejecutar()
        self._deshacer.append(comando)
        self._rehacer.clear()

    def crear(self, tarea):
        self._ejecutar(ComandoCrear(self._repo, self._bus, tarea))
        return tarea.id

    def iniciar(self, id_tarea):
        self._ejecutar(ComandoAvanzar(self._repo, self._bus, id_tarea, "iniciar"))

    def completar(self, id_tarea):
        self._ejecutar(ComandoAvanzar(self._repo, self._bus, id_tarea, "completar"))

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

    def deshacer(self):
        if not self._deshacer:
            return False
        comando = self._deshacer.pop()
        comando.deshacer()
        self._rehacer.append(comando)
        return True

    def rehacer(self):
        if not self._rehacer:
            return False
        comando = self._rehacer.pop()
        comando.ejecutar()
        self._deshacer.append(comando)
        return True
