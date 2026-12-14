using System.Globalization;
using System.Text.RegularExpressions;
using ConsoleApp1.Factory;

namespace ConsoleApp1.Models;

public class Juego
{
    private CultureInfo _cultureInfo = new CultureInfo("es");
    private Personaje[] _listado;
    private static Juego? _instancia;
    private const int BonusXp = 110;
    //private Regex regexClave = new Regex("^[A-Z]{2}:[0-9]{2}$");
    private const string RegexClave = @"\^[A-Z]{2}:[0-9]{2}$";
    private const string RegexRegalar = @"\^[A-Z]{2}:[0-9]{2}[A-Z]{2}:[0-9]{2}:/d$";
    //private Regex regexRegalar = new Regex("^[A-Z]{2}:[0-9]{2}[A-Z]{2}:[0-9]{2}:/d$");
    public static Juego GetInstancia()
    {
        if (_instancia == null)
        {
          return _instancia = new Juego(); 
        }
        return _instancia;
    }
    private Juego()
    {
        GetInstancia();
        _listado = PersonajeFactory.Seed();
    }
/// <summary>
/// Funcion auxiliar usando algoritmo de la burbuja debido a su bajo volumen de datos con ordenamiento de menor a mayor basado en el campo xp 
/// </summary>
    private void Ordenar()
    {
        for (var i = 0; i < _listado.Length; i++)
        {
            if (_listado[i].Xp > _listado[i + 1].Xp)
                (_listado[i], _listado[i + 1]) = (_listado[i + 1], _listado[i]);
        }
    }
/// <summary>
/// Aumenta la cantidad de xp del personaje cuya clave coincide con la introducida siempre que el valor no sea 0 o negativo
/// en caso de de no encontrar la clave informa con mensaje por pantalla y no hace nada
/// </summary>
/// <param name="clave">clave identificatoria del personaje</param>
/// <param name="cantidad">valor de xp a aumentar</param>
    public void GanarExp(string clave, decimal cantidad)
    {
        if (cantidad <= 0)
            Console.WriteLine("Error la cantidad no puede ser menor o igual a cero");
        foreach (var p in _listado)
        {
            if (clave == p.Clave)
            {
                if (p.Subscripcion == Status.Plus)
                    p.Xp += (cantidad * BonusXp);
                else
                {
                    p.Xp += cantidad;
                }
            }
            else
            {
                Console.WriteLine($"La clave {clave} no existe");
            }
        }
    }
/// <summary>
/// Disminuye la cantidad de Xp del personaje con la clave introducida siempre que el valor sea mayor que 0
/// en caso de no encontrar la clave informa por pantalla
/// </summary>
/// <param name="clave"></param>
/// <param name="cantidad"></param>
    public void GastarExp(string clave, decimal cantidad)
    {
        if (cantidad <= 0)
            Console.WriteLine("Error la cantidad a gastar no puede ser menor o igual a cero");
        foreach (var p in _listado)
        {
            if (clave == p.Clave)
            {
                if (p.Xp > cantidad)
                {
                    p.Xp -= (cantidad);
                }  
                else
                {
                    Console.WriteLine($"La cantidad total es inferior a la solicitada, no se puede realizar la operacion");
                }
            }
            else
            {
                Console.WriteLine($"La clave {clave} no existe"); 
            }
        }
    }
/// <summary>
/// Recorre el listado de personaje para comprobar que ambas claves se encuentran en el mismo y almacena la posicion del array de origen y destino
/// en las variables destinoPosicion y origenPosicion despues comprueba si el personaje tiene el estatus plus o no y suma el valor acorde
/// En caso de que destino y origen sean iguales informa del error y no hace nada lo mismo en caso de que no haya suficiente xp en el personaje origen para regalar
/// </summary>
/// <param name="origen">Clave del personaje que realiza la operacion</param>
/// <param name="destino">Clave del personaje que recibe la xp de la operacion</param>
/// <param name="cantidad">Cantidad de xp a regalar</param>
    public void RegalarXp(string origen, string destino, decimal cantidad)
    {
        var destinoPosicion = 0;
        var origenPosicion = 0;
        if(origen== destino)
            Console.WriteLine("No se puede regalar XP a si mismo");
        for(var i =0; i<_listado.Length; i++)
        {
            if (origen != _listado[i].Clave|| destino!= _listado[i].Clave)
                    Console.WriteLine($"Ambas claves deben existir para realizar la operacion");
            if (origen == _listado[i].Clave)
                origenPosicion = i;
            if (destino == _listado[i].Clave)
                destinoPosicion = i;
        }
        
        if (_listado[origenPosicion].Xp < cantidad)
        {
            Console.WriteLine($"La exp del personaje deber ser mayor a la cantidad regalada para realizar la operacion");
        }
        else
        {
            if (_listado[destinoPosicion].Subscripcion == Status.Plus)
            {
                _listado[origenPosicion].Xp -= cantidad;
                _listado[destinoPosicion].Xp += (cantidad *BonusXp);
            }
            else
            {
                _listado[origenPosicion].Xp -= cantidad;
                _listado[destinoPosicion].Xp += cantidad;
            }
        }
    }
/// <summary>
/// Llama a la funcion auxiliar ordenar para ordenar el listado y lo muestra usando el metodo tostring
/// </summary>
    public void ListarPersonajes()
    {
        Ordenar();
        foreach (var p in _listado)
        {
            Console.WriteLine(p.ToString());
        }
    }
    public (string, decimal) ProcesarEntrada()
    {
        string input;
        do
        {
            Console.WriteLine("Introduce la clave y la cantidad en formato-->  LLNN:cantidad");
            input = Console.ReadLine() ?? string.Empty;
            if(!Regex.IsMatch(input, RegexClave))
                Console.WriteLine("Formato de entrada no valido, Formato debe ser--> LLNN:cantidad");
        } while (!Regex.IsMatch(input, RegexClave));

        var partes = input.Split(":");
        var clave = partes[0];
        var cantidad = decimal.Parse(partes[1], CultureInfo.CurrentCulture);
        return (clave, cantidad); 
    }

    public (string, string, decimal) ProcesarEntradaRegalar()
    {
        string input;
        do
        {
            Console.WriteLine("Introduce la clave de origen, la clave destino y la cantidad en formato-->  LLNN:LLNN:cantidad");
            input = Console.ReadLine() ?? string.Empty;
            if(!Regex.IsMatch(input, RegexRegalar))
                Console.WriteLine("Formato de entrada no valido, Formato debe ser Origen,Destino y cantidad --> LLNN:LLNN:cantidad");
        } while (!Regex.IsMatch(input, RegexClave));
        var partes = input.Split(":");
        var claveOrigen = partes[0];
        var claveDestino = partes[1];
        var cantidad = decimal.Parse(partes[3], CultureInfo.CurrentCulture);
        return (claveOrigen, claveDestino,cantidad); 
    }
}