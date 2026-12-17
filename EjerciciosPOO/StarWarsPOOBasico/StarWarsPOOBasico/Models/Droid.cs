namespace StarWarsPOOBasico.Models;

/// <summary>
/// Como no podemos usar herencia vamos a optar por una clase generica que englobe todos los tipos de droide con valores a 0 dependiendo del tipo y validacion en sus respectivos campos
/// </summary>
public class Droid
{
    private Random _rnd = new();
    public Posicion Posicion { get; set; }
    public TipoDroid Modelo { get; set; }

    public int MaxEnergia
    {
        get;
        set
        {
            switch (Modelo)
            {
                case TipoDroid.SW348: value = 50; break; 
                case TipoDroid.SW421: value = 100; break; 
                case TipoDroid.SW447: value = _rnd.Next(100, 151); break;
            }
            field = value; 
        }
    } 

    public int EnergiaActual { get; set; }
    /// <summary>
    /// Campo exclusivo de los droides tipo sw348 
    /// </summary>
    public int Defensa
    {
        get;
        set
        {
            if (Modelo == TipoDroid.SW348)
            {
                var rnd = new Random();
                value = rnd.Next(9, 13);
                field = value;
            }
            field = 0;
        }
    }
/// <summary>
/// Campo exclusivo de los droides del tipo Sw421
/// </summary>
    public int Velocidad 
    {
        get;
        set
        {
            if (Modelo == TipoDroid.SW421)
            {
                value = _rnd.Next(10, 31);
                field = value; 
            }
            field = 0;
        }
    }
    public void Defender47(int cantidad, int dmg) =>  EnergiaActual -= (dmg - cantidad); 
    public void Defender48( int dmg)
    {
        if (dmg < Defensa)
            EnergiaActual -= dmg;
        EnergiaActual -= Defensa;
    }
    public void Defender421(int dmg)
    {
        var prob = _rnd.Next(0, 101);
        if (prob > Velocidad)
            EnergiaActual -= dmg;
    }
}