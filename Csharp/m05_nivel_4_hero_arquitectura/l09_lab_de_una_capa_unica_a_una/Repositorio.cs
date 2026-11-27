public interface IRepositorioContactos
{
    void Agregar(Contacto contacto);
    List<Contacto> Listar();
    bool ExisteCorreo(string correo);
}

public class RepositorioMemoria : IRepositorioContactos
{
    private readonly List<Contacto> _contactos = new();

    public void Agregar(Contacto contacto) => _contactos.Add(contacto);

    public List<Contacto> Listar() => new(_contactos);

    public bool ExisteCorreo(string correo) =>
        _contactos.Any(c => string.Equals(c.Correo, correo, StringComparison.OrdinalIgnoreCase));
}

public class RepositorioArchivo : IRepositorioContactos
{
    private readonly string _ruta;

    public RepositorioArchivo(string ruta)
    {
        _ruta = ruta;
    }

    public void Agregar(Contacto contacto)
    {
        var nombre = contacto.Nombre.Replace(';', ',');
        File.AppendAllText(_ruta, $"{nombre};{contacto.Correo}\n");
    }

    public List<Contacto> Listar()
    {
        if (!File.Exists(_ruta)) return new List<Contacto>();
        return File.ReadAllLines(_ruta)
            .Where(l => l.Trim() != "")
            .Select(l => l.Split(';', 2))
            .Select(p => new Contacto(p[0], p[1]))
            .ToList();
    }

    public bool ExisteCorreo(string correo) =>
        Listar().Any(c => string.Equals(c.Correo, correo, StringComparison.OrdinalIgnoreCase));
}
