from abc import ABC, abstractmethod

class Exportador(ABC):
    def exportar(self, titulo, texto):
        partes = [self.encabezado(titulo), self.cuerpo(texto)]
        pie = self.pie()
        if pie:
            partes.append(pie)
        return "\n".join(partes)

    @abstractmethod
    def encabezado(self, titulo):
        ...

    @abstractmethod
    def cuerpo(self, texto):
        ...

    def pie(self):
        return ""

class ExportadorMarkdown(Exportador):
    def encabezado(self, titulo):
        return "# " + titulo

    def cuerpo(self, texto):
        return texto

class ExportadorHtml(Exportador):
    def encabezado(self, titulo):
        return "<h1>" + titulo + "</h1>"

    def cuerpo(self, texto):
        return "\n".join("<p>" + linea + "</p>" for linea in texto.splitlines())

    def pie(self):
        return "<!-- fin -->"
