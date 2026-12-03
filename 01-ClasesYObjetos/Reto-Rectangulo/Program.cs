var rectangulo1 = new Rectangulo(3,4);
Console.WriteLine(rectangulo1.Area());
Console.WriteLine(rectangulo1.Perimetro());
class Rectangulo
{
    private double ancho;
    private double alto;

    public Rectangulo(double ancho, double alto)
    {
        this.ancho = ancho;
        this.alto = alto;
    }

    public double Area()
    {
        return ancho*alto;
    }

    public double Perimetro()
    {
        return 2*ancho+2*alto;
    }
}