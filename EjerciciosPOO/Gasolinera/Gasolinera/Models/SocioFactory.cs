namespace Gasolinera.Models;

public static class SocioFactory
{

}
    public static Socio [] ObtenerSocios
    {
        Socio socio1 = new Socio()
        {
            Titular = "Joseph Joestar",
            Saldo = 10000.5m,
            LitrosAcumulados = 100,
            TipoCombustible = TipoCombustible.Diesel,
            FechaCreacion = DateTime.UtcNow
        };
        Socio socio2 = new Socio()
        {
            Titular = "Seto Kaiba",
            Saldo = 10000.5m,
            LitrosAcumulados = 10000,
            TipoCombustible = TipoCombustible.Gasolina,
            FechaCreacion = DateTime.UtcNow
        }; 
        Socio socio3 = new Socio()
        {
            Titular = " Ristiano Cronaldo",
            Saldo = 600,
            LitrosAcumulados = 10,
            TipoCombustible = TipoCombustible.Diesel,
            FechaCreacion = DateTime.UtcNow
        };
        Socio socio4 = new Socio()
        {
            Titular = "Mionel Lessi",
            Saldo = 0,
            LitrosAcumulados = 50,
            TipoCombustible = TipoCombustible.Gasolina,
            FechaCreacion = DateTime.UtcNow
        };
        Socio socio5 = new Socio()
        {
            Titular = "Kenry Havil",
            Saldo = 80,
            LitrosAcumulados = 6,
            TipoCombustible = TipoCombustible.Diesel,
            FechaCreacion = DateTime.UtcNow
        };
        Socio[] listado = [socio1, socio2, socio3, socio4, socio5];
        return listado;
    }