class Playlist:
    def __init__(self):
        self._canciones = []

    def agregar(self, titulo):
        self._canciones.append(titulo)

    def __iter__(self):
        for titulo in self._canciones:
            yield titulo

lista = Playlist()
lista.agregar("Alba")
lista.agregar("Marea")

for titulo in lista:
    print(titulo)
# Alba
# Marea

print(list(lista))  # ['Alba', 'Marea']
