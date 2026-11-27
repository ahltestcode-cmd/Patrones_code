import pytest

from gestor.dominio import EN_CURSO, PENDIENTE, TareaBuilder
from gestor.grupos import Grupo
from gestor.repos import RepositorioArchivo, RepositorioMemoria
from gestor.servicio import ServicioTareas
from gestor.soporte import Publicador, PorTitulo

def nueva(titulo, prioridad=3):
    return TareaBuilder().titulo(titulo).prioridad(prioridad).construir()

@pytest.fixture
def montaje():
    bus = Publicador()
    avisos = []
    bus.suscribir(avisos.append)
    return ServicioTareas(RepositorioMemoria(), bus), avisos

@pytest.fixture(params=["memoria", "archivo"])
def repo(request, tmp_path):
    if request.param == "memoria":
        return RepositorioMemoria()
    return RepositorioArchivo(str(tmp_path / "tareas.json"))

# --- Dominio ---
def test_builder_valida_titulo_y_prioridad():
    with pytest.raises(ValueError):
        TareaBuilder().construir()
    with pytest.raises(ValueError):
        TareaBuilder().titulo("x").prioridad(9).construir()

def test_estados_validos_e_invalidos():
    t = nueva("a")
    with pytest.raises(ValueError):
        t.completar()
    t.iniciar()
    assert t.estado is EN_CURSO
    t.completar()
    assert t.estado.nombre == "hecha"
    with pytest.raises(ValueError):
        t.iniciar()

def test_clonar_es_independiente():
    t = TareaBuilder().titulo("a").etiqueta("x").construir()
    c = t.clonar()
    c.etiquetas.append("y")
    assert c is not t
    assert t.etiquetas == ["x"]

# --- Composite e Iterator ---
def test_grupo_anidado():
    a, b, c = nueva("a"), nueva("b"), nueva("c")
    b.iniciar()
    b.completar()
    g = Grupo("G", [a, Grupo("H", [b, c])])
    assert g.pendientes() == 2
    assert [t.titulo for t in g.recorrer()] == ["a", "b", "c"]
    assert Grupo("vacío").pendientes() == 0

# --- Repository: mismo contrato para memoria y archivo ---
def test_contrato_repositorio(repo):
    t = nueva("a")
    repo.guardar(t)
    assert t.id == 1
    leida = repo.obtener(1)
    leida.titulo = "cambiada"
    assert repo.obtener(1).titulo == "a"
    t.iniciar()
    repo.guardar(t)
    assert repo.obtener(1).estado is EN_CURSO
    assert len(repo.listar()) == 1
    repo.eliminar(1)
    assert repo.obtener(1) is None
    assert repo.listar() == []

# --- Servicio ---
def test_deshacer_y_rehacer_crear(montaje):
    servicio, _ = montaje
    servicio.crear(nueva("a"))
    assert len(servicio.listar()) == 1
    assert servicio.deshacer() is True
    assert servicio.listar() == []
    assert servicio.rehacer() is True
    assert len(servicio.listar()) == 1
    assert servicio.rehacer() is False

def test_deshacer_iniciar_restaura_estado(montaje):
    servicio, _ = montaje
    i = servicio.crear(nueva("a"))
    servicio.iniciar(i)
    servicio.deshacer()
    assert servicio.listar()[0].estado is PENDIENTE

def test_accion_nueva_vacia_rehacer(montaje):
    servicio, _ = montaje
    servicio.crear(nueva("a"))
    servicio.deshacer()
    servicio.crear(nueva("b"))
    assert servicio.rehacer() is False

def test_accion_invalida_no_entra_en_el_historial(montaje):
    servicio, _ = montaje
    i = servicio.crear(nueva("a"))
    with pytest.raises(ValueError):
        servicio.completar(i)
    assert servicio.deshacer() is True
    assert servicio.listar() == []

def test_avisos(montaje):
    servicio, avisos = montaje
    i = servicio.crear(nueva("a"))
    servicio.iniciar(i)
    assert avisos == ["Creada: a", "a: pendiente -> en curso"]

def test_estrategias_de_orden(montaje):
    servicio, _ = montaje
    servicio.crear(nueva("b", 1))
    servicio.crear(nueva("a", 2))
    assert [t.titulo for t in servicio.listar()] == ["b", "a"]
    assert [t.titulo for t in servicio.listar(PorTitulo())] == ["a", "b"]

def test_duplicar(montaje):
    servicio, _ = montaje
    i = servicio.crear(TareaBuilder().titulo("a").etiqueta("x").construir())
    servicio.iniciar(i)
    j = servicio.duplicar(i)
    copia = [t for t in servicio.listar() if t.id == j][0]
    assert j != i
    assert copia.titulo == "a (copia)"
    assert copia.estado is PENDIENTE
    assert copia.etiquetas == ["x"]
    assert len(servicio.listar()) == 2
