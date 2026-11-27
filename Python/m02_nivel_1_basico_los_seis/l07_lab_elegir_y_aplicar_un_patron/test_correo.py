import pytest

from correo import CorreoBuilder

def test_correo_valido():
    correo = (
        CorreoBuilder()
        .para("ana@ejemplo.com")
        .para("luis@ejemplo.com")
        .con_asunto("Reunión")
        .con_cuerpo("A las 10")
        .adjuntar("agenda.pdf")
        .marcar_urgente()
        .construir()
    )
    assert correo.destinatarios == ("ana@ejemplo.com", "luis@ejemplo.com")
    assert correo.asunto == "Reunión"
    assert correo.adjuntos == ("agenda.pdf",)
    assert correo.urgente is True

def test_sin_destinatario_falla():
    with pytest.raises(ValueError):
        CorreoBuilder().con_asunto("Hola").construir()

def test_sin_asunto_falla():
    with pytest.raises(ValueError):
        CorreoBuilder().para("ana@ejemplo.com").construir()

def test_correo_construido_no_comparte_estado():
    builder = CorreoBuilder().para("ana@ejemplo.com").con_asunto("Hola")
    primero = builder.construir()
    builder.adjuntar("extra.pdf")
    assert primero.adjuntos == ()
