class Animal:
    def __init__(self, nombre):
        self.nombre = nombre

    def presentarse(self):
        return f"Soy {self.nombre}"

class Gato(Animal):
    def maullar(self):
        return "Miau"

g = Gato("Misi")
print(g.presentarse())  # Soy Misi (heredado)
print(g.maullar())      # Miau (propio)
