def probar():
    a = Configuracion()
    b = Configuracion()
    assert a is b, "deben ser la misma instancia"
    a.idioma = "fr"
    assert b.idioma == "fr", "el cambio debe verse en ambas"
    print("OK")  # OK

probar()
