def procesar(cliente, tipo, lineas, archivo):
    if not lineas:
        raise ValueError("pedido vacio")
    total = 0
    for nombre, precio, cantidad in lineas:
        total += precio * cantidad
    if tipo == "normal":
        pass
    elif tipo == "vip":
        total = total * 0.90
    elif tipo == "empleado":
        total = total * 0.80
    else:
        raise ValueError("tipo desconocido: " + tipo)
    total = round(total, 2)
    with open(archivo, "a", encoding="utf-8") as f:
        f.write(f"{cliente};{tipo};{total:.2f}\n")
    print(f"Pedido de {cliente}: {total:.2f}")
    return total
