# Cada regla es un objeto con el método precio_final.
class Normal:
    def precio_final(self, precio):
        return precio

class Vip:
    def precio_final(self, precio):
        return precio * 0.9

def cobrar(precio, regla):
    return regla.precio_final(precio)

print(cobrar(100, Vip()))     # 90.0
print(cobrar(100, Normal()))  # 100
