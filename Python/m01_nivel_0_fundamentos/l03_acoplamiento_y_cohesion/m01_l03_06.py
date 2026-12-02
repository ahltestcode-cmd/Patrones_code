class Tienda:
    def vender(self, producto, precio):
        iva = precio * 0.21
        total = precio + iva
        print(f\"Factura: {producto} {total}\")
        with open(\"ventas.txt\", \"a\") as f:
            f.write(f\"{producto};{total}\\n\")
