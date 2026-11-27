class Cafe:
    def descripcion(self): return "Café"
    def precio(self): return 2.0

class CafeConLeche(Cafe):
    def descripcion(self): return "Café, leche"
    def precio(self): return 2.5

class CafeConLecheYCaramelo(CafeConLeche):
    def descripcion(self): return "Café, leche, caramelo"
    def precio(self): return 3.0

print(CafeConLecheYCaramelo().descripcion())  # Café, leche, caramelo
