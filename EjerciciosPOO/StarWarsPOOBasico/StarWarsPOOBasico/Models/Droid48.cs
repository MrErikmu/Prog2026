namespace StarWarsPOOBasico.Models;

public class Droid48
{
    public Posicion Posicion { get; set; }
    public TipoDroid Modelo { get; set; }
    public int MaxEnergia { get; set; } = 100;
    public int EnergiaActual { get; set; }

    public int Defensa
    {
        get;
        set
        {
            var rnd = new Random();
            value = rnd.Next(9, 13);
            field = value;
        }
    }

    public void Defender( int dmg)
    {
        if (dmg < Defensa)
            EnergiaActual -= dmg;
        EnergiaActual -= Defensa;
    }
}
 