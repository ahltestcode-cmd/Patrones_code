def precio_final(precio, tipo_cliente):
    if tipo_cliente == "normal":
        return precio
    elif tipo_cliente == "vip":
        return precio * 0.90   # 10 % de descuento
    elif tipo_cliente == "empleado":
        return precio * 0.70   # 30 % de descuento
    else:
        raise ValueError("Tipo desconocido")

print(precio_final(100, "vip"))       # 90.0
print(precio_final(100, "empleado"))  # 70.0
