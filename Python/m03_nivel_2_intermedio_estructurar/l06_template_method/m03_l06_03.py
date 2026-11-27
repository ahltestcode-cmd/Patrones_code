from abc import ABC, abstractmethod

class Informe(ABC):
    def generar(self, datos):
        partes = [self.cabecera()]
        extra = self.nota()            # hook
        if extra:
            partes.append(extra)
        partes += [self.fila(d) for d in datos]
        partes.append(self.pie())
        return "\n".join(partes)

    def nota(self):                    # hook: por defecto no hace nada
        return None

    @abstractmethod
    def cabecera(self): ...
    @abstractmethod
    def fila(self, dato): ...
    @abstractmethod
    def pie(self): ...

class InformeTexto(Informe):
    def cabecera(self): return "== INFORME =="
    def fila(self, dato): return f"- {dato}"
    def pie(self): return "== FIN =="

class InformeConNota(InformeTexto):
    def nota(self): return "(datos provisionales)"

print(InformeTexto().generar(["a"]))
# == INFORME ==
# - a
# == FIN ==
print(InformeConNota().generar(["a"]))
# == INFORME ==
# (datos provisionales)
# - a
# == FIN ==
