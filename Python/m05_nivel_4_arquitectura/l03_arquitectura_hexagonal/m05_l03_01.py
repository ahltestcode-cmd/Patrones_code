from abc import ABC, abstractmethod

class Usuario:
    def __init__(self, email, nombre):
        if "@" not in email:
            raise ValueError("Email no válido")
        self.email = email
        self.nombre = nombre

# Puertos de salida: los define el núcleo
class RepositorioUsuarios(ABC):
    @abstractmethod
    def existe(self, email): ...

    @abstractmethod
    def guardar(self, usuario): ...

class Notificador(ABC):
    @abstractmethod
    def avisar(self, mensaje): ...

# Puerto de entrada
class RegistrarUsuario(ABC):
    @abstractmethod
    def ejecutar(self, email, nombre): ...

# Servicio de aplicación: implementa la entrada y usa las salidas
class ServicioRegistro(RegistrarUsuario):
    def __init__(self, repositorio, notificador):
        self._repositorio = repositorio
        self._notificador = notificador

    def ejecutar(self, email, nombre):
        if self._repositorio.existe(email):
            raise ValueError("El email ya está registrado")
        usuario = Usuario(email, nombre)
        self._repositorio.guardar(usuario)
        self._notificador.avisar(f"Bienvenido, {nombre}")
        return usuario
