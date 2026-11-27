import json
import os

class RepositorioArchivo(RepositorioTareas):
    def __init__(self, ruta):
        self._ruta = ruta

    def _leer(self):
        if not os.path.exists(self._ruta):
            return []
        with open(self._ruta, encoding="utf-8") as f:
            return [Tarea(**d) for d in json.load(f)]

    def _escribir(self, tareas):
        with open(self._ruta, "w", encoding="utf-8") as f:
            json.dump([vars(t) for t in tareas], f)

    def agregar(self, titulo):
        tareas = self._leer()
        nuevo_id = max((t.id for t in tareas), default=0) + 1
        tarea = Tarea(nuevo_id, titulo)
        tareas.append(tarea)
        self._escribir(tareas)
        return tarea

    def obtener(self, id):
        return next((t for t in self._leer() if t.id == id), None)

    def listar(self):
        return self._leer()

    def guardar(self, tarea):
        tareas = [tarea if t.id == tarea.id else t for t in self._leer()]
        self._escribir(tareas)
