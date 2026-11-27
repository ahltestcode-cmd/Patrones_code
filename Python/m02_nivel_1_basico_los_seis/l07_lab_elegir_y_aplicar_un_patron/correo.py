from dataclasses import dataclass

@dataclass(frozen=True)
class Correo:
    destinatarios: tuple[str, ...]
    asunto: str
    cuerpo: str
    adjuntos: tuple[str, ...]
    urgente: bool

class CorreoBuilder:
    def __init__(self) -> None:
        self._destinatarios: list[str] = []
        self._asunto = ""
        self._cuerpo = ""
        self._adjuntos: list[str] = []
        self._urgente = False

    def para(self, destinatario: str) -> "CorreoBuilder":
        self._destinatarios.append(destinatario)
        return self

    def con_asunto(self, asunto: str) -> "CorreoBuilder":
        self._asunto = asunto
        return self

    def con_cuerpo(self, cuerpo: str) -> "CorreoBuilder":
        self._cuerpo = cuerpo
        return self

    def adjuntar(self, archivo: str) -> "CorreoBuilder":
        self._adjuntos.append(archivo)
        return self

    def marcar_urgente(self) -> "CorreoBuilder":
        self._urgente = True
        return self

    def construir(self) -> Correo:
        if not self._destinatarios:
            raise ValueError("Falta al menos un destinatario")
        if not self._asunto:
            raise ValueError("Falta el asunto")
        return Correo(
            tuple(self._destinatarios),
            self._asunto,
            self._cuerpo,
            tuple(self._adjuntos),
            self._urgente,
        )
