from agenda.dominio import Contacto, ErrorAgenda
from agenda.repositorio import RepositorioContactos

class ServicioAgenda:
    def __init__(self, repositorio: RepositorioContactos) -> None:
        self._repositorio = repositorio

    def agregar(self, nombre: str, correo: str) -> None:
        if nombre.strip() == "" or "@" not in correo:
            raise ErrorAgenda("Datos no válidos")
        if self._repositorio.existe_correo(correo):
            raise ErrorAgenda("Correo repetido")
        self._repositorio.agregar(Contacto(nombre.strip(), correo.strip()))

    def listar(self) -> list[Contacto]:
        return sorted(self._repositorio.listar(), key=lambda c: c.nombre)
