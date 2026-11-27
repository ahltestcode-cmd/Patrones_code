import pytest

from notificaciones.mensaje import MensajeBuilder

def base():
    return MensajeBuilder().con_asunto("Hola").con_cuerpo("Cuerpo")

def test_construye_mensaje_valido():
    m = base().con_correo("ana@example.com").con_prioridad("alta").construir()
    assert m.correo == "ana@example.com"
    assert m.prioridad == "alta"
    assert m.telefono is None

def test_prioridad_por_defecto_es_normal():
    assert base().con_correo("a@b.c").construir().prioridad == "normal"

def test_sin_destino_falla():
    with pytest.raises(ValueError):
        base().construir()

def test_sin_cuerpo_falla():
    with pytest.raises(ValueError):
        MensajeBuilder().con_correo("a@b.c").construir()

def test_prioridad_invalida_falla():
    with pytest.raises(ValueError):
        base().con_correo("a@b.c").con_prioridad("urgente").construir()
