class Archivo:
    def __init__(self, nombre, tamano):
        self.nombre = nombre
        self.tamano = tamano

    def calcular_tamano(self):
        return self.tamano

    def listar(self):
        return self.nombre

    # mañana: exportar_json, comprimir, auditar...

if __name__ == "__main__":
    print(Archivo("a.txt", 10).listar())  # a.txt
