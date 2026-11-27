from flujo import Flujo
from pasos import PasoAutomatico, PasoAprobacion, VisitanteDescripcion

def plantilla():
    return Flujo("base").agregar(PasoAutomatico("A", "x")).agregar(PasoAprobacion("B", "jefe"))

def test_recorre_en_orden():
    assert [p.nombre for p in plantilla()] == ["A", "B"]

def test_recorre_en_inverso():
    assert [p.nombre for p in plantilla().inverso()] == ["B", "A"]

def test_dos_recorridos_son_independientes():
    flujo = plantilla()
    primero = iter(flujo)
    segundo = iter(flujo)
    assert next(primero).nombre == "A"
    assert next(segundo).nombre == "A"
    assert next(primero).nombre == "B"

def test_aceptar_entrega_cada_paso_al_visitante():
    textos = plantilla().aceptar(VisitanteDescripcion())
    assert textos == ["Ejecutar 'A' -> x", "Aprobar 'B' (jefe)"]

def test_clon_es_independiente_de_la_plantilla():
    original = plantilla()
    copia = original.clonar("urgente").agregar(PasoAutomatico("C", "y"))
    assert len(original) == 2
    assert len(copia) == 3
    assert copia.nombre == "urgente"
    assert original.nombre == "base"
