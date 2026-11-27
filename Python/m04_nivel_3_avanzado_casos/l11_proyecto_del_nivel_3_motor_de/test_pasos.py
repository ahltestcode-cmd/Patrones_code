from pasos import PasoAprobacion, PasoAutomatico, VisitanteDescripcion, VisitanteContador

def test_descripcion_de_aprobacion():
    paso = PasoAprobacion("Revisar", "jefe")
    assert paso.aceptar(VisitanteDescripcion()) == "Aprobar 'Revisar' (jefe)"

def test_descripcion_de_automatico():
    paso = PasoAutomatico("Registrar", "guardar")
    assert paso.aceptar(VisitanteDescripcion()) == "Ejecutar 'Registrar' -> guardar"

def test_contador_cuenta_cada_tipo():
    pasos = [PasoAutomatico("A", "x"), PasoAprobacion("B", "r"), PasoAprobacion("C", "r")]
    contador = VisitanteContador()
    for paso in pasos:
        paso.aceptar(contador)
    assert contador.aprobaciones == 2
    assert contador.automaticos == 1
