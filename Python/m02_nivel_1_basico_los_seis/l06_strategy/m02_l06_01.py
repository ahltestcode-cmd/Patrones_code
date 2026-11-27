class Envio:
    def __init__(self, tipo):
        self.tipo = tipo

    def coste(self, peso_kg):
        if self.tipo == "estandar":
            return 3.0 + 0.5 * peso_kg
        elif self.tipo == "express":
            return 8.0 + 1.0 * peso_kg
        else:
            raise ValueError("tipo desconocido")

print(Envio("estandar").coste(2))  # 4.0
print(Envio("express").coste(2))   # 10.0
