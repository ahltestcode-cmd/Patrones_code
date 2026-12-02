from abc import ABC, abstractmethod

class Tarea:
    def __init__(self, id, titulo):
        self.id = id
        self.titulo = titulo
        self.hecha = False

class RepositorioTareas(ABC):
    @abstractmethod
    def agregar(self, tarea): ...

    @abstractmethod
    def obtener(self, id): ...

    @abstractmethod
    def listar(self): ...

    @abstractmethod
    def eliminar(self, id): ...

class RepositorioMemoria(RepositorioTareas):
    def __init__(self):
        self._tareas = {}

    def agregar(self, tarea):
        self._tareas[tarea.id] = tarea

    def obtener(self, id):
        return self._tareas.get(id)  # None si no existe

    def listar(self):
        return list(self._tareas.values())  # copia: no exponemos el diccionario

    def eliminar(self, id):
        self._tareas.pop(id, None)

repo = RepositorioMemoria()
repo.agregar(Tarea(1, "Estudiar"))
print(repo.obtener(1).titulo)  # Estudiar
print(len(repo.listar()))      # 1
print(repo.obtener(99))        # None
