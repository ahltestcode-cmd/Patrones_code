class Animal:
    def hablar(self):
        return "..."

class Perro(Animal):  # flecha de Perro hacia Animal
    def hablar(self):
        return "Guau"

print(Perro().hablar())  # Guau
