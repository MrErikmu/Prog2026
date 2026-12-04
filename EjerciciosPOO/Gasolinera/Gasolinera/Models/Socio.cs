namespace Gasolinera.Models;

public class Socio
{
    public required string Titular { get; init; }
    public decimal Saldo { get; set; }
    public double LitrosAcumulados { get; set; } = 0;
    public DateTime FechaCreacion { get; init; } = DateTime.Now;
    public Enum TipoCombustible { get; set; }
    
}
