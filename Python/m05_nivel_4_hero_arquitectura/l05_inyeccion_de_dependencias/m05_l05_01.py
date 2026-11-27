class EmisorCorreo:
    def enviar(self, destino, texto):
        # Simula un envío real (red, servidor SMTP...)
        print(f"Correo real a {destino}: {texto}")

class ServicioBienvenida:
    def __init__(self):
        self._emisor = EmisorCorreo()  # dependencia creada dentro

    def dar_bienvenida(self, usuario):
        self._emisor.enviar(f"{usuario}@mail.com", f"Hola, {usuario}")

ServicioBienvenida().dar_bienvenida("ana")
# Salida: Correo real a ana@mail.com: Hola, ana
