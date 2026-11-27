import pytest

from editor import Editor
from exportadores import Exportador, ExportadorHtml, ExportadorMarkdown

def test_arbol_cuenta_parrafos_anidados():
    editor = Editor("T")
    seccion = editor.agregar_seccion("A")
    editor.agregar_parrafo("uno", seccion)
    editor.agregar_parrafo("dos", seccion)
    editor.agregar_parrafo("tres")
    assert editor.contar_parrafos() == 3
    assert editor.render() == "## A\nuno\ndos\ntres"

def test_formatos_se_apilan_en_orden():
    uno = Editor("T")
    uno.agregar_parrafo("Hola")
    uno.formatear(0, "negrita")
    uno.formatear(0, "cursiva")
    assert uno.render() == "_**Hola**_"
    otro = Editor("T")
    otro.agregar_parrafo("Hola")
    otro.formatear(0, "cursiva")
    otro.formatear(0, "negrita")
    assert otro.render() == "**_Hola_**"

def test_deshacer_y_rehacer_agregar():
    editor = Editor("T")
    editor.agregar_parrafo("a")
    editor.agregar_parrafo("b")
    assert editor.deshacer() is True
    assert editor.render() == "a"
    assert editor.rehacer() is True
    assert editor.render() == "a\nb"

def test_deshacer_formato_restaura_original():
    editor = Editor("T")
    editor.agregar_parrafo("Hola")
    editor.formatear(0, "negrita")
    editor.deshacer()
    assert editor.render() == "Hola"

def test_nueva_accion_vacia_rehacer():
    editor = Editor("T")
    editor.agregar_parrafo("a")
    editor.deshacer()
    editor.agregar_parrafo("b")
    assert editor.rehacer() is False
    assert editor.render() == "b"

def test_deshacer_sin_historial():
    assert Editor("T").deshacer() is False

def test_formato_desconocido():
    editor = Editor("T")
    editor.agregar_parrafo("Hola")
    with pytest.raises(ValueError):
        editor.formatear(0, "subrayado")

def test_exportador_markdown():
    editor = Editor("Informe")
    editor.agregar_parrafo("Hola")
    assert editor.exportar(ExportadorMarkdown()) == "# Informe\nHola"

def test_exportador_html():
    editor = Editor("Informe")
    editor.agregar_parrafo("Hola")
    esperado = "<h1>Informe</h1>\n<p>Hola</p>\n<!-- fin -->"
    assert editor.exportar(ExportadorHtml()) == esperado

def test_plantilla_respeta_el_orden():
    class Espia(Exportador):
        def __init__(self):
            self.llamadas = []

        def encabezado(self, titulo):
            self.llamadas.append("encabezado")
            return titulo

        def cuerpo(self, texto):
            self.llamadas.append("cuerpo")
            return texto

        def pie(self):
            self.llamadas.append("pie")
            return ""

    espia = Espia()
    espia.exportar("T", "texto")
    assert espia.llamadas == ["encabezado", "cuerpo", "pie"]
