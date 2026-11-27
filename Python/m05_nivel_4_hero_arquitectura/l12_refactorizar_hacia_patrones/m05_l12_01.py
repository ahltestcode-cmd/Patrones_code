def precio_final(precio, tipo):
    if tipo == "normal":
        return precio
    elif tipo == "vip":
        return precio * 0.8
    elif tipo == "empleado":
        return precio * 0.5
    else:
        raise ValueError(f"Tipo desconocido: {tipo}")

if __name__ == "__main__":
    print(precio_final(100, "vip"))  # 80.0
