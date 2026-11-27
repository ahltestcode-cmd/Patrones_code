# Continúa con las clases de la sección anterior
class CanalFalso(Canal):
    def __init__(self):
        self.recibidos = []

    def enviar(self, mensaje):
        self.recibidos.append(mensaje)
        return "ok"

class AvisoDePrueba(Aviso):
    def __init__(self):
        self.canal = CanalFalso()

    def crear_canal(self):
        return self.canal

aviso = AvisoDePrueba()
resultado = aviso.notificar("Hola")
assert resultado == "ok"
assert aviso.canal.recibidos == ["Hola"]
print("Prueba superada")  # Prueba superada
