class Contador:
    def __init__(self):
        self.valor = 0

    def incrementar(self):
        if self.valor < 3:
            self.valor += 1
        print(f"Valor: {self.valor}")  # mezcla regla y presentación

c = Contador()
for _ in range(5):
    c.incrementar()
# Valor: 1
# Valor: 2
# Valor: 3
# Valor: 3
# Valor: 3
