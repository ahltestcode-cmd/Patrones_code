class ServicioPrecios:
    def __init__(self):
        self.llamadas = 0

    def precio(self, producto):
        self.llamadas += 1  # simula una consulta lenta
        datos = {"pan": 1.2, "leche": 0.9}
        return datos[producto]

servicio = ServicioPrecios()
servicio.precio("pan")
servicio.precio("pan")
servicio.precio("pan")
print(servicio.llamadas)  # 3: tres consultas para el mismo dato
