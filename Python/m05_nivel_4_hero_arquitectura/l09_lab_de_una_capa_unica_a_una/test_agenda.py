import pytest
from agenda.dominio import Contacto, ErrorAgenda
from agenda.main import presentar
from agenda.repositorio import RepositorioArchivo, RepositorioMemoria
from agenda.servicio import ServicioAgenda

@pytest.fixture
def servicio():
    return ServicioAgenda(RepositorioMemoria())

def test_agregar_valido(servicio):
    servicio.agregar("Ana", "ana@x.com")
    assert servicio.listar() == [Contacto("Ana", "ana@x.com")]

def test_nombre_vacio(servicio):
    with pytest.raises(ErrorAgenda):
        servicio.agregar("  ", "ana@x.com")

def test_correo_sin_arroba(servicio):
    with pytest.raises(ErrorAgenda):
        servicio.agregar("Ana", "ana.x.com")

def test_correo_repetido_sin_distinguir_mayusculas(servicio):
    servicio.agregar("Ana", "ana@x.com")
    with pytest.raises(ErrorAgenda, match="repetido"):
        servicio.agregar("Otra", "ANA@X.COM")

def test_listar_ordenado_por_nombre(servicio):
    servicio.agregar("Zoe", "z@x.com")
    servicio.agregar("Ana", "a@x.com")
    assert [c.nombre for c in servicio.listar()] == ["Ana", "Zoe"]

def test_archivo_persiste_entre_instancias(tmp_path):
    ruta = str(tmp_path / "datos.txt")
    ServicioAgenda(RepositorioArchivo(ruta)).agregar("Ana", "a@x.com")
    otro = ServicioAgenda(RepositorioArchivo(ruta))
    assert otro.listar() == [Contacto("Ana", "a@x.com")]
    with pytest.raises(ErrorAgenda):
        otro.agregar("Ana2", "A@x.com")

def test_archivo_inexistente_lista_vacia(tmp_path):
    assert RepositorioArchivo(str(tmp_path / "no.txt")).listar() == []

def test_presentacion_con_entrada_falsa(servicio):
    respuestas = iter(["Ana", "sin-arroba"])
    salida = []
    presentar(servicio, leer=lambda _: next(respuestas), escribir=salida.append)
    assert salida == ["Error: Datos no válidos"]
