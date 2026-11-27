class Carpeta:
    def __init__(self, nombre, hijos=None):
        self.nombre = nombre
        self._hijos = hijos or []

    def __iter__(self):
        yield self.nombre
        for hijo in self._hijos:
            yield from hijo

arbol = Carpeta("raiz", [Carpeta("a", [Carpeta("a1")]), Carpeta("b")])
print(list(arbol))  # ['raiz', 'a', 'a1', 'b']
