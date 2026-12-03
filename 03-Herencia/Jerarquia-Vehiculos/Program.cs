var auto = new Auto("ABC123", 4);
var moto = new Moto("XYZ987");

Console.WriteLine(auto.Detalle());
Console.WriteLine(moto.Detalle());
class Vehiculo
{
    protected string Placa;
    public Vehiculo(string placa)
    {
        Placa = placa;
    }

    public string Describir()
    {
        return $"Vehículo {Placa}";
    }
}

class Auto : Vehiculo
{
    private int Puertas;
    public Auto (string placa, int puertas) : base(placa)
    {
        Puertas = puertas;
    }

    public string Detalle()
    {
        return $"{Describir()} con {Puertas} puertas";
    }
}

class Moto : Vehiculo
{
    public Moto(string placa) : base(placa)
    {
        
    }
    public string Detalle()
    {
        return $"{Describir()} de dos ruedas";
    }
}

