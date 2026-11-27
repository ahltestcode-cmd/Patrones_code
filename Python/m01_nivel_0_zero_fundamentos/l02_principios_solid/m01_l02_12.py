class Informe:
    def __init__(self, datos):
        self.datos = datos

    def exportar(self, formato):
        if formato == "csv":
            return ",".join(map(str, self.datos))
        elif formato == "json":
            return str(list(self.datos))

    def enviar_por_correo(self):
        print("Enviando informe por SMTP...")
