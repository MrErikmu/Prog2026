namespace StarWarsPOOBasico.Models;

public class Droid421
{
    private Random _rnd = new Random();
    public Posicion Posicion { get; set; }
    public TipoDroid Modelo { get; set; }
    public int MaxEnergia
    {
        get;
        set
        {
            value = _rnd.Next(100, 151);
            field = value;
        }
    }

    public int EnergiaActual { get; set; }

    public int Velocidad
    {
        get;
        set
        {
            value = _rnd.Next(10, 31);
            field = value;
        }
    }

    public void Defender(int dmg)
    {
        var prob = _rnd.Next(0, 101);
        if (prob > Velocidad)
            EnergiaActual -= dmg;
    }
}
 