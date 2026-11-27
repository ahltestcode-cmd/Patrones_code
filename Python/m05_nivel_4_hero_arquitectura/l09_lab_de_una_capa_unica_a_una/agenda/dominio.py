from dataclasses import dataclass

class ErrorAgenda(Exception):
    """Fallo de una regla de negocio."""

@dataclass(frozen=True)
class Contacto:
    nombre: str
    correo: str
