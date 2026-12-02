class Ave:
    pass

class AveVoladora(Ave):
    def volar(self):
        return "vuelo"

class Gorrion(AveVoladora):
    pass

class Pinguino(Ave):
    def nadar(self):
        return "nado"

def despegar(ave):
    return ave.volar()

print(despegar(Gorrion()))  # vuelo
