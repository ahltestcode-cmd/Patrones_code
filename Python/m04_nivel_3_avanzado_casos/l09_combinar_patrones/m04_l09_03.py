class Editor:  # ConcreteMediator
    def __init__(self, lienzo):
        self.lienzo = lienzo
        self.seleccion = None

    def notificar(self, emisor, evento, datos=None):
        if evento == "seleccionar":
            self.seleccion = datos
        elif evento == "duplicar" and self.seleccion is not None:
            copia = self.seleccion.clonar()  # Prototype
            copia.x += 10
            self.lienzo.agregar(copia)

class Boton:  # Colleague
    def __init__(self, mediador, nombre):
        self.mediador = mediador
        self.nombre = nombre
    def pulsar(self, datos=None):
        self.mediador.notificar(self, self.nombre, datos)

lienzo = Lienzo()
render = RenderTexto()
original = CirculoV(0, 0, 2, render)
lienzo.agregar(original)

editor = Editor(lienzo)
Boton(editor, "seleccionar").pulsar(original)
Boton(editor, "duplicar").pulsar()

for forma in lienzo:
    print(forma.dibujar())
# circulo(0,0,r=2)
# circulo(10,0,r=2)
