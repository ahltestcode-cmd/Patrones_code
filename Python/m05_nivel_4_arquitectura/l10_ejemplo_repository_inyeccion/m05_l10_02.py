import copy

class RepositorioMemoria(RepositorioTareas):
    def __init__(self):
        self._tareas = {}
        self._siguiente_id = 1

    def agregar(self, titulo):
        tarea = Tarea(self._siguiente_id, titulo)
        self._siguiente_id += 1
        self._tareas[tarea.id] = copy.copy(tarea)
        return tarea

    def obtener(self, id):
        t = self._tareas.get(id)
        return copy.copy(t) if t else None

    def listar(self):
        return [copy.copy(t) for t in self._tareas.values()]

    def guardar(self, tarea):
        self._tareas[tarea.id] = copy.copy(tarea)
