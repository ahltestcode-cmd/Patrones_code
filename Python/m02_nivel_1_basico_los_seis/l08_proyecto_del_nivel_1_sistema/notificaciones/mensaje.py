from dataclasses import dataclass

PRIORIDADES = ("baja", "normal", "alta")

@dataclass(frozen=True)
class Mensaje:
    asunto: str
    cuerpo: str
    correo: str | None
    telefono: str | None
    prioridad: str

class MensajeBuilder:
    def __init__(self):
        self._asunto = ""
        self._cuerpo = ""
        self._correo = None
        self._telefono = None
        self._prioridad = "normal"

    def con_asunto(self, asunto):
        self._asunto = asunto
        return self

    def con_cuerpo(self, cuerpo):
        self._cuerpo = cuerpo
        return self

    def con_correo(self, correo):
        self._correo = correo
        return self

    def con_telefono(self, telefono):
        self._telefono = telefono
        return self

    def con_prioridad(self, prioridad):
        self._prioridad = prioridad
        return self

    def construir(self):
        if not self._correo and not self._telefono:
            raise ValueError("Hace falta correo o teléfono")
        if not self._cuerpo:
            raise ValueError("El cuerpo es obligatorio")
        if self._prioridad not in PRIORIDADES:
            raise ValueError(f"Prioridad no válida: {self._prioridad}")
        return Mensaje(self._asunto, self._cuerpo, self._correo,
                       self._telefono, self._prioridad)
