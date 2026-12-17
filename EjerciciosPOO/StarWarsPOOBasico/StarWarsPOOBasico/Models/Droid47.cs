namespace StarWarsPOOBasico.Models;

public class Droid47
{
    public Posicion Posicion { get; set; }
    public TipoDroid Modelo { get; set; }
    public int MaxEnergia { get; set; } = 50;
    public int EnergiaActual { get; set; }
    public void Defender(int cantidad, int dmg) =>  EnergiaActual -= (dmg - cantidad); 
}
 