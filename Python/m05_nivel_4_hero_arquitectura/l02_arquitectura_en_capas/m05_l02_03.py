from abc import ABC, abstractmethod

class Repositorio(ABC):  # contrato que usa el negocio
    @abstractmethod
    def guardar(self, titulo): ...

    @abstractmethod
    def listar(self): ...

class RepositorioMemoria(Repositorio):
    def __init__(self):
        self._tareas = []

    def guardar(self, titulo):
        self._tareas.append(titulo)

    def listar(self):
        return list(self._tareas)

class ServicioTareas:
    def __init__(self, repositorio: Repositorio):
        self._repositorio = repositorio

    def añadir(self, titulo):
        limpio = titulo.strip()
        if not limpio:
            raise ValueError("El título no puede estar vacío")
        self._repositorio.guardar(limpio)

servicio = ServicioTareas(RepositorioMemoria())
servicio.añadir("Leer")
print("Servicio listo")  # Servicio listo
