var gerente = new Gerente("Ana", 5000000, 800000);

Console.WriteLine($"{gerente.Nombre}: {gerente.Total()}");
class Empleado
{
    public string Nombre{ get; }
    protected decimal Salario;

    public Empleado(string nombre, decimal salario)
    {
        Nombre = nombre;
        Salario = salario;
    }
}

sealed class Gerente : Empleado
{
    private decimal Bono;

    public Gerente(string nombre, decimal salario, decimal bono) : base(nombre, salario)
    {
        Bono = bono;
    }

    public decimal Total()
    {
        return Salario + Bono;
    }
}