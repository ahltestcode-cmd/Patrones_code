namespace FlujosTrabajo;

public class Solicitud
{
    public string Solicitante { get; }
    public decimal Importe { get; }
    public string Estado { get; set; } = "nueva";
    public string Motivo { get; set; } = "";

    public Solicitud(string solicitante, decimal importe)
    {
        Solicitante = solicitante;
        Importe = importe;
    }
}
