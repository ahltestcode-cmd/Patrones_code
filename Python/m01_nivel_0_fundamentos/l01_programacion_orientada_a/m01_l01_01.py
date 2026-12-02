class Cuenta:
    def __init__(self, titular, saldo):
        self.titular = titular   # atributo de instancia
        self.saldo = saldo

    def describir(self):
        return f"{self.titular}: {self.saldo} EUR"

c = Cuenta("Ana", 100)
print(c.describir())  # Ana: 100 EUR
