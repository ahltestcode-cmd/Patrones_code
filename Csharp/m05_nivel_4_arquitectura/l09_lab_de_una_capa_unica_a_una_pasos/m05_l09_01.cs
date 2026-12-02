var contactos = new List<(string, string)>();
void Agenda()
{
    var nombre = Console.ReadLine() ?? "";
    var correo = Console.ReadLine() ?? "";
    if (nombre.Trim() == "" || !correo.Contains('@')) { Console.WriteLine("Datos no válidos"); return; }
    if (contactos.Any(c => c.Item2.ToLower() == correo.ToLower())) { Console.WriteLine("Correo repetido"); return; }
    contactos.Add((nombre, correo));
    foreach (var c in contactos.OrderBy(c => c.Item1)) Console.WriteLine($"{c.Item1} {c.Item2}");
}
