from abc import ABC, abstractmethod

class Informe(ABC):
    def generar(self, datos):          # método plantilla
        partes = [self.cabecera()]
        for d in datos:
            partes.append(self.fila(d))
        partes.append(self.pie())
        return "\n".join(partes)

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

class InformeHtml(Informe):
    def cabecera(self): return "<h1>INFORME</h1>\n<ul>"
    def fila(self, dato): return f"<li>{dato}</li>"
    def pie(self): return "</ul>"

print(InformeTexto().generar(["a", "b"]))
# == INFORME ==
# - a
# - b
# == FIN ==
print(InformeHtml().generar(["a"]))
# <h1>INFORME</h1>
# <ul>
# <li>a</li>
# </ul>
