public class ServicioAgenda
{
    private readonly IRepositorioContactos _repositorio;

    public ServicioAgenda(IRepositorioContactos repositorio)
    {
        _repositorio = repositorio;
    }

    public void Agregar(string nombre, string correo)
    {
        if (nombre.Trim() == "" || !correo.Contains('@'))
            throw new ErrorAgenda("Datos no válidos");
        if (_repositorio.ExisteCorreo(correo))
            throw new ErrorAgenda("Correo repetido");
        _repositorio.Agregar(new Contacto(nombre.Trim(), correo.Trim()));
    }

    public List<Contacto> Listar() =>
        _repositorio.Listar().OrderBy(c => c.Nombre, StringComparer.Ordinal).ToList();
}
