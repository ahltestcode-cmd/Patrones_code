class Circulo:
    def dibujar(self):
        raise NotImplementedError

class CirculoTexto(Circulo):
    def dibujar(self):
        print("(o) circulo en texto")

class CirculoVectorial(Circulo):
    def dibujar(self):
        print("<circle/> circulo vectorial")

# Y habría que repetir todo para Cuadrado:
# CuadradoTexto, CuadradoVectorial...

CirculoTexto().dibujar()      # (o) circulo en texto
CirculoVectorial().dibujar()  # <circle/> circulo vectorial
