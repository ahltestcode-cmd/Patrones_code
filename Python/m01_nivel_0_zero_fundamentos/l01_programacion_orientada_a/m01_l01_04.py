class Animal:
    def sonido(self):
        return "..."

class Perro(Animal):
    def sonido(self):
        return "Guau"

class Gato(Animal):
    def sonido(self):
        return "Miau"

for a in [Perro(), Gato(), Animal()]:
    print(a.sonido())  # Guau, Miau, ...
