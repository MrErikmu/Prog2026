using Banca.Models;
// Importar dependencia y configurar la consola para que muestre el saldo en euros.
using System.Globalization;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("es-ES");

var cuenta1 = new CuentaBancaria("12345678A", "Ana García")
{
    Titular = "Ana García",
    Dni = "12345678A",
    EstadoCuenta = EstadoCuenta.Operativa,
    Saldo = 1500.50m
};

var cuenta2 = new CuentaBancaria("11223344C", "Lucía Martín")
{
    Titular = "Lucía Martín",
    Dni = "11223344C",
    EstadoCuenta = EstadoCuenta.Bloqueada,
    Saldo = 0m
};
cuenta1.RetirarSaldo(200);
cuenta1.MostarInfoCuenta();
try
{
    cuenta2.IngresarSaldo(-220);
}
catch (Exception ex)
{
   Console.WriteLine(ex.Message);
}
cuenta2.MostarInfoCuenta();