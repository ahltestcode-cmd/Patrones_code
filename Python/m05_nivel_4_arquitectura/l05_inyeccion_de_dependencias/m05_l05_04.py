import sys

def main(canal):
    emisor = EmisorSms() if canal == "sms" else EmisorCorreo()
    servicio = ServicioBienvenida(emisor)  # montaje en un único sitio
    servicio.dar_bienvenida("marta")

main("sms")
# Salida: SMS a marta: Hola, marta
