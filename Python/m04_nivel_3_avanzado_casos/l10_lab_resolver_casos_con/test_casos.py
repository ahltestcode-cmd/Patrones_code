from arbol import Nodo
from historial import Editor, Historial
from validaciones import EdadMinima, Registro, crear_cadena

def test_registro_valido():
    assert crear_cadena().validar(Registro("Ana", "a@b.com", 30)) is None

def test_cada_regla_falla_por_separado():
    cadena = crear_cadena()
    assert cadena.validar(Registro(" ", "a@b.com", 30)) == "El nombre es obligatorio"
    assert cadena.validar(Registro("Ana", "ab.com", 30)) == "El email no es válido"
    assert cadena.validar(Registro("Ana", "a@b.com", 17)) == "Edad mínima: 18"

def test_gana_el_primer_error():
    assert crear_cadena().validar(Registro("", "x", 1)) == "El nombre es obligatorio"

def test_manejador_aislado():
    assert EdadMinima(21).validar(Registro("Ana", "a@b.com", 20)) == "Edad mínima: 21"

def test_deshacer_restaura_estado():
    editor = Editor()
    historial = Historial(editor)
    editor.escribir("a")
    historial.guardar()
    editor.escribir("b")
    assert historial.deshacer() is True
    assert editor.texto == "a"

def test_deshacer_varios_niveles():
    editor = Editor()
    historial = Historial(editor)
    for palabra in ["a", "b", "c"]:
        historial.guardar()
        editor.escribir(palabra)
    historial.deshacer()
    historial.deshacer()
    assert editor.texto == "a"

def test_deshacer_sin_historial():
    editor = Editor()
    assert Historial(editor).deshacer() is False

def test_la_foto_no_cambia():
    editor = Editor()
    editor.escribir("a")
    foto = editor.guardar()
    editor.escribir("b")
    editor.restaurar(foto)
    assert editor.texto == "a"

def crear_arbol():
    raiz = Nodo("docs")
    raiz.agregar(Nodo("a").agregar(Nodo("a1")).agregar(Nodo("a2"))).agregar(Nodo("b"))
    return raiz

def test_profundidad():
    assert list(crear_arbol()) == ["docs", "a", "a1", "a2", "b"]

def test_anchura():
    assert list(crear_arbol().anchura()) == ["docs", "a", "b", "a1", "a2"]

def test_un_solo_nodo():
    assert list(Nodo("solo")) == ["solo"]

def test_recorridos_independientes():
    raiz = crear_arbol()
    primero = iter(raiz)
    segundo = iter(raiz)
    assert next(primero) == "docs"
    assert next(primero) == "a"
    assert next(segundo) == "docs"
