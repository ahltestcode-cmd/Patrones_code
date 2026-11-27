from editor import Editor
from exportadores import ExportadorMarkdown

editor = Editor("Informe")
intro = editor.agregar_seccion("Introducción")
editor.agregar_parrafo("Hola mundo", intro)
editor.formatear(0, "negrita", intro)
editor.formatear(0, "cursiva", intro)
print(editor.exportar(ExportadorMarkdown()))
editor.deshacer()
print(editor.render())
editor.rehacer()
print(editor.render())
