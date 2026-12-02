class Ave:
    def volar(self):
        return "vuelo"

class Pinguino(Ave):
    def volar(self):
        raise NotImplementedError("no vuelo")  # rompe el contrato

def despegar(ave):
    return ave.volar()

print(despegar(Ave()))  # vuelo
# despegar(Pinguino()) lanzaría NotImplementedError
