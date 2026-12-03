var libro1 = new Libro("El principito", "Antoine");
var libro2 = new Libro("El coronel no tiene quien le escriba");

libro1.Prestar();

Console.WriteLine(libro1.Descripcion());
Console.WriteLine(libro2.Descripcion());
class Libro
{
    private string titulo;
    private string autor;
    private bool prestado;

    public Libro(string titulo, string autor)
    {
        this.titulo = titulo;
        this.autor = autor;
        this.prestado = false;
    }

    public Libro(string titulo):this(titulo, "Anónimo")
    {
        
    }

    public void Prestar()
    {
        prestado = true;
    }

    public string Descripcion()
    {
        string estado;

        if(prestado == true)
        {
            estado = "Prestado";
        }
        else
        {
            estado = "Disponible";
        }
        return $"{titulo} - {autor} [{estado}]";
    }
}