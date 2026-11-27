class TamanoVisitante(Visitante):
    def visitar_archivo(self, archivo):
        return archivo.tamano

    def visitar_carpeta(self, carpeta):
        return sum(h.aceptar(self) for h in carpeta.hijos)

class ListadoVisitante(Visitante):
    def __init__(self):
        self.lineas = []
        self._nivel = 0

    def visitar_archivo(self, archivo):
        self.lineas.append("  " * self._nivel + archivo.nombre)

    def visitar_carpeta(self, carpeta):
        self.lineas.append("  " * self._nivel + carpeta.nombre + "/")
        self._nivel += 1
        for hijo in carpeta.hijos:
            hijo.aceptar(self)
        self._nivel -= 1

if __name__ == "__main__":
    raiz = Carpeta("raiz", [
        Archivo("a.txt", 10),
        Carpeta("docs", [Archivo("b.md", 5), Archivo("c.md", 7)]),
    ])
    print(raiz.aceptar(TamanoVisitante()))  # 22
    listado = ListadoVisitante()
    raiz.aceptar(listado)
    print("\n".join(listado.lineas))
    # raiz/
    #   a.txt
    #   docs/
    #     b.md
    #     c.md
