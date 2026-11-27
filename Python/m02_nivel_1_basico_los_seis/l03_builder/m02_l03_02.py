class Pizza:
    def __init__(self, tamano, masa, ingredientes, extra_queso, para_llevar):
        self.tamano = tamano
        self.masa = masa
        self.ingredientes = ingredientes
        self.extra_queso = extra_queso
        self.para_llevar = para_llevar

    def __str__(self):
        extras = ", ".join(self.ingredientes) or "sin ingredientes"
        return (f"Pizza {self.tamano} de masa {self.masa} con {extras}"
                f" (queso extra: {self.extra_queso}, llevar: {self.para_llevar})")

class PizzaBuilder:
    def __init__(self):
        self._tamano = "mediana"
        self._masa = "clasica"
        self._ingredientes = []
        self._extra_queso = False
        self._para_llevar = False

    def con_tamano(self, tamano):
        self._tamano = tamano
        return self

    def con_masa(self, masa):
        self._masa = masa
        return self

    def agregar_ingrediente(self, ingrediente):
        self._ingredientes.append(ingrediente)
        return self

    def con_extra_queso(self):
        self._extra_queso = True
        return self

    def para_llevar(self):
        self._para_llevar = True
        return self

    def construir(self):
        return Pizza(self._tamano, self._masa, list(self._ingredientes),
                     self._extra_queso, self._para_llevar)

pizza = (PizzaBuilder()
         .con_tamano("grande")
         .con_masa("fina")
         .agregar_ingrediente("jamon")
         .agregar_ingrediente("piña")
         .con_extra_queso()
         .construir())
print(pizza)
# Pizza grande de masa fina con jamon, piña (queso extra: True, llevar: False)
