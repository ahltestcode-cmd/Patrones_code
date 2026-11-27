class Reproductor:
    def __init__(self):
        self.estado = "parado"

    def play(self):
        if self.estado == "parado":
            self.estado = "reproduciendo"
            print("Empieza la música")
        elif self.estado == "pausa":
            self.estado = "reproduciendo"
            print("Se reanuda")
        else:
            print("Ya está sonando")

    def pausa(self):
        if self.estado == "reproduciendo":
            self.estado = "pausa"
            print("En pausa")
        else:
            print("Nada que pausar")

r = Reproductor()
r.play()   # Empieza la música
r.pausa()  # En pausa
r.play()   # Se reanuda
