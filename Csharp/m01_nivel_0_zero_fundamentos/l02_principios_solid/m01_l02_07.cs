interface ITrabajador
{
    string Trabajar();
    string Comer();
}

class Robot : ITrabajador
{
    public string Trabajar() => "trabajando";
    public string Comer() => ""; // un robot no come: método sobrante
}
