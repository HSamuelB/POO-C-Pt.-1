var cuenta = new CuentaBancaria();

cuenta.Titular = "   Laura Gómez   ";
cuenta.Depositar(500000);

Console.WriteLine($"{cuenta.Titular}|{cuenta.Saldo}|{cuenta.Retirar(600000)}");

cuenta.Retirar(200000);

Console.WriteLine(cuenta.Saldo);

class CuentaBancaria
{
    public decimal Saldo { get; private set; }

    public string Titular
    {
        get;
        set
        {
            field = value.Trim();
        }
    } = "";
    public void Depositar(decimal monto)
    {
        if (monto <= 0)
        {
            throw new ArgumentException("El monto debe ser positivo");
        }

        Saldo += monto;
    }

    public bool Retirar(decimal monto)
    {
        if(monto <= 0 || monto > Saldo)
        {
            return false;
        }
        
            Saldo -= monto;
            return true;        
    }
}