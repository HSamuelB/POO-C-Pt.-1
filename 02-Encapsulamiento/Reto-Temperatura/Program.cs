var temperatura = new Temperatura();

temperatura.Celsius = 100;

Console.WriteLine(temperatura.Fahrenheit);
class Temperatura
{
    public double Celsius
    {
        get; 
        set
        {
            if(value < -273.15)
            {
                throw new ArgumentOutOfRangeException(nameof(Celsius));
            }

            field = value;
        }
    }

    public double Fahrenheit => Celsius * 9 / 5 + 32;
}