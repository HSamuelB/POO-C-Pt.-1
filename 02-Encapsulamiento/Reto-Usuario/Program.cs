var usuario = new Usuario
{
    Email = "a@b.co"
};

Console.WriteLine($"{usuario.Email} {usuario.Rol}");
class Usuario
{
    public required string Email {get; init;}
    public string Rol {get; init;} = "invitado";
}