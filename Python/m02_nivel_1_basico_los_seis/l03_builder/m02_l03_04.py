class PizzaBuilder:
    def __init__(self):
        self._ingredientes = []
        self._masa = "clasica"

    def con_masa(self, masa):
        self._masa = masa
        return self

    def agregar_ingrediente(self, ingrediente):
        self._ingredientes.append(ingrediente)
        return self

    def construir(self):
        return (self._masa, list(self._ingredientes))

class Director:
    def margarita(self, builder):
        return (builder.con_masa("fina")
                .agregar_ingrediente("tomate")
                .agregar_ingrediente("mozzarella")
                .construir())

print(Director().margarita(PizzaBuilder()))
# ('fina', ['tomate', 'mozzarella'])
