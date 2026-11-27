class Pizza:
    def __init__(self, masa, ingredientes):
        self.masa = masa
        self.ingredientes = ingredientes

class PizzaBuilder:
    def __init__(self):
        self._masa = "clasica"
        self._ingredientes = []

    def con_masa(self, masa):
        self._masa = masa
        return self

    def agregar_ingrediente(self, ingrediente):
        self._ingredientes.append(ingrediente)
        return self

    def construir(self):
        if not self._ingredientes:
            raise ValueError("La pizza necesita al menos un ingrediente")
        if len(self._ingredientes) > 5:
            raise ValueError("Maximo 5 ingredientes")
        return Pizza(self._masa, list(self._ingredientes))

try:
    PizzaBuilder().con_masa("fina").construir()
except ValueError as e:
    print(e)  # La pizza necesita al menos un ingrediente

ok = PizzaBuilder().agregar_ingrediente("queso").construir()
print(ok.ingredientes)  # ['queso']
