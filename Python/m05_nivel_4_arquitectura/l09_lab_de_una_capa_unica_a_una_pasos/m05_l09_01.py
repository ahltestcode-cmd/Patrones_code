contactos = []

def agenda():
    nombre = input("Nombre: ")
    correo = input("Correo: ")
    if nombre.strip() == "" or "@" not in correo:
        print("Datos no válidos")
        return
    for c in contactos:
        if c[1].lower() == correo.lower():
            print("Correo repetido")
            return
    contactos.append((nombre, correo))
    for c in sorted(contactos):
        print(c[0], c[1])
