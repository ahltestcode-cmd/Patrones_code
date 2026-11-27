def atender(gravedad):
    if gravedad <= 1:
        return "Nivel 1: resuelto por el chatbot"
    elif gravedad <= 3:
        return "Nivel 2: resuelto por un técnico"
    elif gravedad <= 5:
        return "Nivel 3: resuelto por un ingeniero"
    else:
        return "Sin manejador: escalar a dirección"

print(atender(2))  # Nivel 2: resuelto por un técnico
print(atender(9))  # Sin manejador: escalar a dirección
