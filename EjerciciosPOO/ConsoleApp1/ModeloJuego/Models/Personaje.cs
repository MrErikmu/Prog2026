namespace ConsoleApp1.Models;

public class Personaje
{
    public string Clave { get; set; }
    public string Nombre { get; set; }
    public Status Subscripcion { get; set; }
    public decimal Xp { get; set; }
    public override string ToString()
    {
        return $"Clave: {Clave} Nombre: {Nombre} Status: {Subscripcion} XP total: {Xp:c2} ";
    }
}