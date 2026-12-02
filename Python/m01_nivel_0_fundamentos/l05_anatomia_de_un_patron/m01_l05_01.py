def precio_final(importe, tipo):
    if tipo == "normal":
        return importe
    elif tipo == "vip":
        return importe * 0.9
    elif tipo == "black_friday":
        return importe * 0.7
    raise ValueError("tipo desconocido")

print(precio_final(100, "vip"))  # 90.0
