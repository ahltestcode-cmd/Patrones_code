class Grupo:
    def __init__(self, titulo, hijos=None):
        self.titulo = titulo
        self.hijos = list(hijos or [])

    def agregar(self, hijo):
        self.hijos.append(hijo)

    def pendientes(self):
        return sum(h.pendientes() for h in self.hijos)

    def recorrer(self):
        for hijo in self.hijos:
            yield from hijo.recorrer()
