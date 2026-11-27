class Utilidades:
    def calcular_iva(self, importe):
        return importe * 0.21

    def formatear_fecha(self, dia, mes, anio):
        return f"{dia:02d}/{mes:02d}/{anio}"

    def validar_email(self, texto):
        return "@" in texto

u = Utilidades()
print(u.calcular_iva(100))         # 21.0
print(u.formatear_fecha(5, 3, 2026))  # 05/03/2026
print(u.validar_email("a@b.com"))  # True
