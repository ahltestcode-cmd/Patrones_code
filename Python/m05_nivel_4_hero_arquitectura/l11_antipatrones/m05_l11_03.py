def procesar(cantidad, cliente_vip, cupon):
    if cantidad > 0:
        if cliente_vip:
            if cupon == "EXTRA":
                total = cantidad * 10 * 0.7
            else:
                total = cantidad * 10 * 0.9
        else:
            if cupon == "EXTRA":
                total = cantidad * 10 * 0.8
            else:
                total = cantidad * 10
        return total
    else:
        return -1

print(procesar(2, True, "EXTRA"))  # 14.0
