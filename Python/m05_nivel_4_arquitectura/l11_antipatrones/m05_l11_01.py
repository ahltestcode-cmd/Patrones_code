class GestorPedidos:
    def __init__(self):
        self.lineas = []  # (nombre, precio)

    def agregar(self, nombre, precio):
        self.lineas.append((nombre, precio))

    def total(self):
        return sum(precio for _, precio in self.lineas)

    def recibo(self):
        texto = "\n".join(f"{n}: {p:.2f}" for n, p in self.lineas)
        return texto + f"\nTOTAL: {self.total():.2f}"

    def guardar(self, ruta):
        with open(ruta, "w", encoding="utf-8") as f:
            f.write(self.recibo())

    def avisar(self, correo):
        print(f"Enviando recibo a {correo}")

g = GestorPedidos()
g.agregar("Libro", 12.5)
g.agregar("Lápiz", 1.5)
print(g.recibo())
# Libro: 12.50
# Lápiz: 1.50
# TOTAL: 14.00
