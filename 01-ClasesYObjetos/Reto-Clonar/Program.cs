var p1 = new Punto(1, 2);
var p2 = p1.Clonar();

p1.X = 99;

Console.WriteLine(p1.X);
Console.WriteLine(p2.X);

class Punto
{
    public int X;
    public int Y;

    public Punto(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Punto Clonar()
    {
        return new Punto(X,Y);
    }
}