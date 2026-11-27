class Archivo:
    def __init__(self, nombre, tamano):
        self.nombre = nombre
        self.tamano = tamano

class Carpeta:
    def __init__(self, nombre):
        self.nombre = nombre
        self.elementos = []

def tamano_total(elemento):
    if isinstance(elemento, Archivo):
        return elemento.tamano
    total = 0
    for hijo in elemento.elementos:
        total += tamano_total(hijo)
    return total

carpeta = Carpeta("docs")
carpeta.elementos.append(Archivo("a.txt", 10))
carpeta.elementos.append(Archivo("b.txt", 20))
print(tamano_total(carpeta))  # 30
