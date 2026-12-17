namespace StarWarsPOOBasico.Models;

public static class DroidFactory
{
    public static Droid?[,]SeedCampo(int tam, int numDroid)
    {
        var rnd = new Random();
        var contador = 0;
        var campoBatalla = new Droid?[tam, tam];
        {
            for (var i = 0; i < campoBatalla.GetLength(0); i++)
            {
                for (var j = 0; j < campoBatalla.GetLength(1); j++)
                {
                    campoBatalla[i, j] = CrearDroide();
                    contador++;
                }
            }
        }
        return campoBatalla;
    }
}