def probar_precios():
    assert precio_final(100, "normal") == 100
    assert precio_final(100, "vip") == 80.0
    assert precio_final(100, "empleado") == 50.0
    try:
        precio_final(100, "otro")
        assert False, "debía lanzar ValueError"
    except ValueError:
        pass
    print("Todo en verde")

if __name__ == "__main__":
    probar_precios()  # Todo en verde
