class BebidaFalsa(Bebida):
    def descripcion(self): return "X"
    def precio(self): return 10.0

# Reutiliza Bebida y Leche de la sección anterior
assert Leche(BebidaFalsa()).precio() == 10.5
assert Leche(BebidaFalsa()).descripcion() == "X, leche"
print("OK")  # OK
