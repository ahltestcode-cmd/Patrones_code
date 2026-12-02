import pytest
from pedidos.adaptadores import RepositorioArchivo, RepositorioMemoria
from pedidos.nucleo import Pedido

@pytest.fixture(params=["memoria", "archivo"])
def repo(request, tmp_path):
    if request.param == "memoria":
        return RepositorioMemoria()
    return RepositorioArchivo(str(tmp_path / "p.txt"))

def test_vacio(repo):
    assert repo.listar() == []

def test_agregar_y_listar(repo):
    repo.agregar(Pedido(1, "Ana", "vip", 9.0))
    assert repo.listar() == [Pedido(1, "Ana", "vip", 9.0)]

def test_listar_devuelve_copia(repo):
    repo.agregar(Pedido(1, "Ana", "vip", 9.0))
    repo.listar().clear()
    assert len(repo.listar()) == 1

def test_archivo_persiste_entre_instancias(tmp_path):
    ruta = str(tmp_path / "p.txt")
    RepositorioArchivo(ruta).agregar(Pedido(1, "Ana", "vip", 9.0))
    assert RepositorioArchivo(ruta).listar() == [Pedido(1, "Ana", "vip", 9.0)]

def test_archivo_lee_formato_heredado(tmp_path):
    ruta = tmp_path / "p.txt"
    ruta.write_text("Ana;vip;9.00\n", encoding="utf-8")
    assert RepositorioArchivo(str(ruta)).listar() == [Pedido(1, "Ana", "vip", 9.0)]
