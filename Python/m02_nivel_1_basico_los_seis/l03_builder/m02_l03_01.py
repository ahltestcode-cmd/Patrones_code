class Pizza:
    def __init__(self, tamano, masa, ingredientes, extra_queso, para_llevar):
        self.tamano = tamano
        self.masa = masa
        self.ingredientes = ingredientes
        self.extra_queso = extra_queso
        self.para_llevar = para_llevar

# ¿Qué significan esos True y False al leer la llamada?
p = Pizza("grande", "fina", ["jamon", "piña"], True, False)
print(p.tamano, p.extra_queso)  # grande True
