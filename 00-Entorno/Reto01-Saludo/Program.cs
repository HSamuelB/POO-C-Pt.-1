var saludo = new Saludo();

Console.WriteLine(saludo.Decir("Estrella"));

class Saludo
{
    public string Decir(string nombre)
    {
        return "Hola, " + nombre;
    }
}