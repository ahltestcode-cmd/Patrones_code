class EmisorEspia(Emisor):
    def __init__(self):
        self.enviados = []

    def enviar(self, destino, texto):
        self.enviados.append((destino, texto))

def probar_bienvenida():
    espia = EmisorEspia()
    ServicioBienvenida(espia).dar_bienvenida("luis")
    assert espia.enviados == [("luis", "Hola, luis")]
    print("OK: el servicio envía un mensaje de bienvenida")

probar_bienvenida()
# Salida: OK: el servicio envía un mensaje de bienvenida
