class Estado:
    nombre = ""

    def iniciar(self, tarea):
        raise ValueError(f"No se puede iniciar una tarea {self.nombre}")

    def completar(self, tarea):
        raise ValueError(f"No se puede completar una tarea {self.nombre}")

class Pendiente(Estado):
    nombre = "pendiente"

    def iniciar(self, tarea):
        tarea.estado = EN_CURSO

class EnCurso(Estado):
    nombre = "en curso"

    def completar(self, tarea):
        tarea.estado = HECHA

class Hecha(Estado):
    nombre = "hecha"

PENDIENTE, EN_CURSO, HECHA = Pendiente(), EnCurso(), Hecha()
ESTADOS = {e.nombre: e for e in (PENDIENTE, EN_CURSO, HECHA)}

class Tarea:
    def __init__(self, titulo, prioridad=3, etiquetas=None):
        self.id = None
        self.titulo = titulo
        self.prioridad = prioridad
        self.etiquetas = list(etiquetas or [])
        self.estado = PENDIENTE

    def iniciar(self):
        self.estado.iniciar(self)

    def completar(self):
        self.estado.completar(self)

    def pendientes(self):
        return 0 if self.estado is HECHA else 1

    def recorrer(self):
        yield self

    def clonar(self):
        copia = Tarea(self.titulo, self.prioridad, self.etiquetas)
        copia.id = self.id
        copia.estado = self.estado
        return copia

class TareaBuilder:
    def __init__(self):
        self._titulo = ""
        self._prioridad = 3
        self._etiquetas = []

    def titulo(self, titulo):
        self._titulo = titulo
        return self

    def prioridad(self, prioridad):
        self._prioridad = prioridad
        return self

    def etiqueta(self, etiqueta):
        self._etiquetas.append(etiqueta)
        return self

    def construir(self):
        if not self._titulo.strip():
            raise ValueError("La tarea necesita título")
        if not 1 <= self._prioridad <= 5:
            raise ValueError("La prioridad va de 1 a 5")
        return Tarea(self._titulo, self._prioridad, self._etiquetas)
