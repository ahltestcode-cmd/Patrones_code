class Falso:
    def __init__(self):
        self.llamadas = []
    def precio(self, producto):
        self.llamadas.append(producto)
        return 1.0

# Reutiliza ProxyCachePrecios de la sección anterior
falso = Falso()
proxy = ProxyCachePrecios(falso)
proxy.precio("x")
proxy.precio("x")
proxy.precio("y")
assert falso.llamadas == ["x", "y"]
print("OK")  # OK
