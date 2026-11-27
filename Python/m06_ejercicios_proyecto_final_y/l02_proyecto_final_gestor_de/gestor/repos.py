import json
import os
from abc import ABC, abstractmethod

from gestor.dominio import ESTADOS, Tarea

class RepositorioTareas(ABC):
    @abstractmethod
    def guardar(self, tarea):
        ...

    @abstractmethod
    def obtener(self, id_tarea):
        ...

    @abstractmethod
    def eliminar(self, id_tarea):
        ...

    @abstractmethod
    def listar(self):
        ...

class RepositorioMemoria(RepositorioTareas):
    def __init__(self):
        self._datos = {}
        self._siguiente = 1

    def guardar(self, tarea):
        if tarea.id is None:
            tarea.id = self._siguiente
            self._siguiente += 1
        self._datos[tarea.id] = tarea.clonar()

    def obtener(self, id_tarea):
        tarea = self._datos.get(id_tarea)
        return tarea.clonar() if tarea else None

    def eliminar(self, id_tarea):
        self._datos.pop(id_tarea, None)

    def listar(self):
        return [self._datos[i].clonar() for i in sorted(self._datos)]

class RepositorioArchivo(RepositorioTareas):
    def __init__(self, ruta):
        self._ruta = ruta

    def _leer(self):
        if not os.path.exists(self._ruta):
            return {}
        with open(self._ruta, encoding="utf-8") as f:
            return {d["id"]: d for d in json.load(f)}

    def _escribir(self, datos):
        with open(self._ruta, "w", encoding="utf-8") as f:
            json.dump(list(datos.values()), f, ensure_ascii=False, indent=2)

    @staticmethod
    def _a_tarea(d):
        tarea = Tarea(d["titulo"], d["prioridad"], d["etiquetas"])
        tarea.id = d["id"]
        tarea.estado = ESTADOS[d["estado"]]
        return tarea

    def guardar(self, tarea):
        datos = self._leer()
        if tarea.id is None:
            tarea.id = max(datos, default=0) + 1
        datos[tarea.id] = {
            "id": tarea.id,
            "titulo": tarea.titulo,
            "prioridad": tarea.prioridad,
            "etiquetas": list(tarea.etiquetas),
            "estado": tarea.estado.nombre,
        }
        self._escribir(datos)

    def obtener(self, id_tarea):
        d = self._leer().get(id_tarea)
        return self._a_tarea(d) if d else None

    def eliminar(self, id_tarea):
        datos = self._leer()
        datos.pop(id_tarea, None)
        self._escribir(datos)

    def listar(self):
        datos = self._leer()
        return [self._a_tarea(datos[i]) for i in sorted(datos)]
