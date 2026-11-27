using System;
using System.Collections.Generic;

public class Alumno
{
    public string Nombre { get; }
    public Alumno(string nombre) { Nombre = nombre; }
}

public class Profesor
{
    private readonly List<Alumno> alumnos = new List<Alumno>();

    public void Matricular(Alumno alumno) => alumnos.Add(alumno);
    public int Total => alumnos.Count;
}

public class Programa
{
    public static void Main()
    {
        var ana = new Alumno("Ana"); // existe por sí misma
        var prof = new Profesor();
        prof.Matricular(ana);
        Console.WriteLine(prof.Total);  // 1
        Console.WriteLine(ana.Nombre);  // Ana
    }
}
