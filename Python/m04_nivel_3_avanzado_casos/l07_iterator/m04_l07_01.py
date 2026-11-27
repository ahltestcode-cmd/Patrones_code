class Playlist:
    def __init__(self):
        self.canciones = []  # público: el cliente lo ve

    def agregar(self, titulo):
        self.canciones.append(titulo)

lista = Playlist()
lista.agregar("Alba")
lista.agregar("Marea")

for i in range(len(lista.canciones)):
    print(lista.canciones[i])
# Alba
# Marea
