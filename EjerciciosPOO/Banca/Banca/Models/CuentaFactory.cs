namespace Banca.Models;

public static class CuentaFactory
{
    public static CuentaBancaria[] GetSeed()
    {
        var cuenta1 = new CuentaBancaria()
        {
            Titular = "Ana García",
            Dni = "12345678A",
            Disponibilidad = EstadoCuenta.Operativa,
            Saldo = 1500.50m
        };
        var cuenta2 = new CuentaBancaria()
        {
            Titular = "Lucía Martín",
            Dni = "11223344C",
            Disponibilidad = EstadoCuenta.Bloqueada,
            Saldo = 0m
        };
        var cuenta3 = new CuentaBancaria()
        {
            Titular = "Pedro Gomez",
            Dni = "11223365D",
            Disponibilidad = EstadoCuenta.Bloqueada,
            Saldo = 0m
        };
        var cuenta4 = new CuentaBancaria()
        {
            Titular = "Enrique Sanchez",
            Dni = "49223344F",
            Disponibilidad = EstadoCuenta.Operativa,
            Saldo = 2000000m
        };
        var cuenta5 = new CuentaBancaria()
        {
            Titular = "Alfonso Moreno",
            Dni = "33223344S",
            Disponibilidad = EstadoCuenta.Bloqueada,
            Saldo = 0m
        };
        return [cuenta1, cuenta2, cuenta3, cuenta4, cuenta5];
    }
}