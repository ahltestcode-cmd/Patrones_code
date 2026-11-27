from comandos import AgregarNodo, AplicarFormato, Historial
from documento import Parrafo, Seccion
from formatos import Cursiva, Negrita

FORMATOS = {"negrita": Negrita, "cursiva": Cursiva}

class Editor:
    def __init__(self, titulo):
        self.titulo = titulo
        self._raiz = Seccion("")
        self._historial = Historial()

    def agregar_seccion(self, titulo):
        seccion = Seccion(titulo)
        self._historial.ejecutar(AgregarNodo(self._raiz, seccion))
        return seccion

    def agregar_parrafo(self, texto, seccion=None):
        destino = self._raiz if seccion is None else seccion
        self._historial.ejecutar(AgregarNodo(destino, Parrafo(texto)))

    def formatear(self, indice, formato, seccion=None):
        if formato not in FORMATOS:
            raise ValueError(f"Formato desconocido: {formato}")
        destino = self._raiz if seccion is None else seccion
        self._historial.ejecutar(AplicarFormato(destino, indice, FORMATOS[formato]))

    def deshacer(self):
        return self._historial.deshacer()

    def rehacer(self):
        return self._historial.rehacer()

    def render(self):
        return self._raiz.render()

    def contar_parrafos(self):
        return self._raiz.contar()

    def exportar(self, exportador):
        return exportador.exportar(self.titulo, self.render())
