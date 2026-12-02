using System.Collections.Generic;

public class Tarea
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public bool Completada { get; set; }

    public Tarea Copiar() => new Tarea { Id = Id, Titulo = Titulo, Completada = Completada };
}

public interface IRepositorioTareas
{
    Tarea Agregar(string titulo);
    Tarea? Obtener(int id);
    List<Tarea> Listar();
    void Guardar(Tarea tarea);
}
