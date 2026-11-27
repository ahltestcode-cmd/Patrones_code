class Email:
    def enviar(self, mensaje):
        return f"Email: {mensaje}"

class Sms:
    def enviar(self, mensaje):
        return f"SMS: {mensaje}"

def avisar(canal, mensaje):
    if canal == "email":
        medio = Email()
    elif canal == "sms":
        medio = Sms()
    else:
        raise ValueError("canal desconocido")
    return medio.enviar(mensaje)

print(avisar("sms", "Hola"))  # SMS: Hola
