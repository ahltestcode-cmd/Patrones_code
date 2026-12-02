class CorreoSmtp:
    def enviar(self, texto):
        print(f"SMTP: {texto}")

class Registro:
    def __init__(self):
        self.canal = CorreoSmtp()  # dependencia fija

    def alta(self, nombre):
        self.canal.enviar(f"Bienvenido {nombre}")

Registro().alta("Ana")  # SMTP: Bienvenido Ana
