namespace Banca.Models;

//
public class CuentaBancaria(string dni, string titular)
{
    public required string Titular { get; init; } = titular;
    public required string Dni { get; init; } = dni;

    public decimal Saldo { get;
        set
        {
            if (value < 0)
                throw new Exception("El saldo no puede ser negativo");
            field = value;
        } 
    }
    public required Enum EstadoCuenta { get; set; }
    
    public void IngresarSaldo(decimal cantidad)
    {
        if (cantidad < 0)
            throw new Exception("El saldo a ingresar no puede ser negativo");
        Saldo += cantidad;
    }

    public void RetirarSaldo(decimal cantidad)
    {
        if(cantidad>Saldo) 
            throw new Exception("La cantidad solicitada es mayor que el saldo disponible ");
        Saldo -= cantidad;
    }

    public void MostarInfoCuenta()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("        DATOS DE LA CUENTA          ");
        Console.WriteLine("====================================");
        Console.WriteLine($"Titular: {Titular}");
        Console.WriteLine($"DNI: {Dni}");
        Console.WriteLine($"Estado de cuenta: {EstadoCuenta}");
        Console.WriteLine($"Saldo: {Saldo:C2} ");
        Console.WriteLine("====================================");
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is CuentaBancaria cuenta)
            return cuenta.Titular == Titular && cuenta.Dni == Dni;
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Titular, Dni);
    }

    public override string ToString()
    {
        return $"Titular: {Titular} DNI: {Dni} Estado de cuenta: {EstadoCuenta} Saldo: {Saldo:C2}";
    }
}