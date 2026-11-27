class Impresora:
    def imprimir(self, texto):
        print("Imprimiendo:", texto)

class Informe:
    def enviar(self, impresora):  # dependencia: solo aparece como parámetro
        impresora.imprimir("Informe mensual")

Informe().enviar(Impresora())  # Imprimiendo: Informe mensual
