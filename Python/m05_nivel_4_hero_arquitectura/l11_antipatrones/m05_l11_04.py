PRECIO_UNITARIO = 10

def descuento(cliente_vip, cupon):
    base = 0.1 if cliente_vip else 0.0
    extra = 0.2 if cupon == "EXTRA" else 0.0
    return base + extra

def procesar(cantidad, cliente_vip, cupon):
    if cantidad <= 0:
        raise ValueError("La cantidad debe ser positiva")
    return cantidad * PRECIO_UNITARIO * (1 - descuento(cliente_vip, cupon))

print(procesar(2, True, "EXTRA"))  # 14.0
