var perro = new Perro("Rex", "Labrador");

Console.WriteLine(perro.Nombre);
Console.WriteLine(perro.Raza);
class Animal
{
    public string Nombre { get; }

    public Animal(string nombre)
    {
        Nombre = nombre;
        Console.WriteLine("Constructor Animal");
    }
}

class Perro : Animal
{
    public string Raza { get; }

    public Perro(string nombre, string raza) : base(nombre)
    {
        Raza = raza;    
        Console.WriteLine("Constructor Perro");
    }
}