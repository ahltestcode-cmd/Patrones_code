def descuento(tipo, precio):
    if tipo == "normal":
        return precio
    elif tipo == "vip":
        return precio * 0.9
    # un tipo nuevo obliga a editar esta función

print(descuento("vip", 100))  # 90.0
