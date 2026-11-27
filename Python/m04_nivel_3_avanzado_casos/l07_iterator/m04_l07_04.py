class Playlist:
    def __init__(self):
        self._canciones = []

    def agregar(self, titulo):
        self._canciones.append(titulo)

    def __iter__(self):
        yield from self._canciones

    def inverso(self):
        for i in range(len(self._canciones) - 1, -1, -1):
            yield self._canciones[i]

lista = Playlist()
for t in ("Alba", "Marea", "Faro"):
    lista.agregar(t)

print(list(lista))            # ['Alba', 'Marea', 'Faro']
print(list(lista.inverso()))  # ['Faro', 'Marea', 'Alba']
