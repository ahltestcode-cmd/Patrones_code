class Informe:
    def generar(self):
        ventas = [100, 250, 50]          # obtiene datos
        total = sum(ventas)              # calcula
        print(f"Total: {total}")         # presenta

Informe().generar()  # Total: 400
