class Solicitud:
    def __init__(self, solicitante, importe):
        self.solicitante = solicitante
        self.importe = importe
        self.estado = "nueva"
        self.motivo = ""
