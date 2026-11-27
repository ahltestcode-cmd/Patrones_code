class InformeTexto:
    def generar(self, datos):
        salida = "== INFORME ==\n"
        for d in datos:
            salida += f"- {d}\n"
        salida += "== FIN =="
        return salida

class InformeHtml:
    def generar(self, datos):
        salida = "<h1>INFORME</h1>\n<ul>\n"
        for d in datos:
            salida += f"<li>{d}</li>\n"
        salida += "</ul>"
        return salida

print(InformeTexto().generar(["a", "b"]))
# == INFORME ==
# - a
# - b
# == FIN ==
