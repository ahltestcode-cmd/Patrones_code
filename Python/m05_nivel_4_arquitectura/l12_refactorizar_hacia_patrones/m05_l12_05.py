def exportar(datos, formato):
    if formato == "csv":
        return \",\".join(str(d) for d in datos)
    elif formato == "pipe":
        return \"|\".join(str(d) for d in datos)
    raise ValueError(formato)
