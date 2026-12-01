import dataclasses
import math

import pytest

from nivel0 import Circulo, Rectangulo, area_total
from nivel1 import Envio, EnvioEstandar, EnvioExpress, Recogida
from nivel2 import Corchetes, Exclamacion, TextoSimple
from nivel3 import ContieneDigito, LongitudMinima, SinEspacios
from nivel4 import RepositorioMemoria, RepositorioTareas, ServicioTareas, Tarea


def cadena():
    return LongitudMinima(6, ContieneDigito(SinEspacios()))


# Nivel 0
def test_area_circulo():
    assert Circulo(2).area() == pytest.approx(4 * math.pi)


def test_medida_cero_es_valida():
    assert Rectangulo(0, 5).area() == 0
    assert Circulo(0).area() == 0


def test_circulo_negativo_falla():
    with pytest.raises(ValueError):
        Circulo(-1)


def test_alto_negativo_falla():
    with pytest.raises(ValueError):
        Rectangulo(2, -1)


def test_area_total_lista_vacia():
    assert area_total([]) == 0


# Nivel 1
def test_coste_con_peso_cero():
    assert EnvioEstandar().coste(0) == 3.0
    assert EnvioExpress().coste(0) == 8.0
    assert Recogida().coste(0) == 0.0


def test_coste_con_peso_decimal():
    assert EnvioEstandar().coste(2.5) == pytest.approx(4.25)
    assert EnvioExpress().coste(2.5) == pytest.approx(10.5)


def test_cambiar_y_volver():
    envio = Envio(Recogida())
    assert envio.coste(10) == 0.0
    envio.cambiar(EnvioExpress())
    assert envio.coste(10) == 18.0
    envio.cambiar(EnvioEstandar())
    assert envio.coste(10) == 8.0


# Nivel 2
def test_texto_sin_decorar():
    assert TextoSimple("hola").render() == "hola"


def test_decoradores_repetidos():
    assert Corchetes(Corchetes(TextoSimple("hola"))).render() == "[[hola]]"
    assert Exclamacion(Exclamacion(TextoSimple("hola"))).render() == "hola!!"


# Nivel 3
def test_longitud_exacta_es_valida():
    assert cadena().validar("abcde1") is None


def test_longitud_justo_por_debajo():
    assert cadena().validar("abcd1") == "Mínimo 6 caracteres"


def test_cadena_vacia():
    assert cadena().validar("") == "Mínimo 6 caracteres"


def test_el_orden_de_la_cadena_importa():
    # Sin dígito y con espacio: gana el eslabón que va antes.
    assert cadena().validar("abc def") == "Falta un dígito"


def test_longitud_minima_con_otro_minimo():
    assert LongitudMinima(3).validar("ab") == "Mínimo 3 caracteres"
    assert LongitudMinima(3).validar("abc") is None


def test_eslabon_suelto_sin_siguiente():
    assert SinEspacios().validar("a b") == "No debe tener espacios"
    assert ContieneDigito().validar("a1") is None


# Nivel 4
def test_crear_asigna_ids_consecutivos():
    servicio = ServicioTareas(RepositorioMemoria())
    t1 = servicio.crear("a")
    t2 = servicio.crear("b")
    assert (t1.id, t1.titulo, t1.hecha) == (1, "a", False)
    assert (t2.id, t2.titulo, t2.hecha) == (2, "b", False)


def test_completar_guarda_la_tarea_hecha():
    repo = RepositorioMemoria()
    servicio = ServicioTareas(repo)
    servicio.crear("a")
    servicio.completar(1)
    assert repo.obtener(1).hecha is True
    assert repo.obtener(1).titulo == "a"


def test_completar_todas_deja_pendientes_vacio():
    servicio = ServicioTareas(RepositorioMemoria())
    servicio.crear("a")
    servicio.crear("b")
    servicio.completar(1)
    servicio.completar(2)
    assert servicio.pendientes() == []


def test_completar_dos_veces_no_falla():
    servicio = ServicioTareas(RepositorioMemoria())
    servicio.crear("a")
    servicio.completar(1)
    servicio.completar(1)
    assert servicio.pendientes() == []


def test_tarea_es_inmutable():
    tarea = Tarea(1, "a")
    with pytest.raises(dataclasses.FrozenInstanceError):
        tarea.hecha = True


def test_repositorio_vacio_obtener_devuelve_none():
    assert RepositorioMemoria().obtener(1) is None


def test_servicio_usa_el_repositorio_inyectado():
    class RepoFalso(RepositorioTareas):
        def __init__(self):
            self.guardadas = []

        def guardar(self, tarea):
            self.guardadas.append(tarea)

        def obtener(self, id):
            return None

        def listar(self):
            return list(self.guardadas)

    repo = RepoFalso()
    ServicioTareas(repo).crear("x")
    assert repo.guardadas == [Tarea(1, "x")]
