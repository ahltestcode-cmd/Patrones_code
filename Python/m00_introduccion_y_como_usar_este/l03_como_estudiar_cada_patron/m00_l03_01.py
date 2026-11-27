# Código SIN patrón: cada tipo de cliente nuevo obliga a editar esta función.
def precio_final(precio, tipo):
    if tipo == "normal":
        return precio
    if tipo == "vip":
        return precio * 0.9
    raise ValueError("tipo desconocido")

print(precio_final(100, "vip"))  # 90.0
