using System.Text.RegularExpressions;
using ConsoleApp1.Models;
// regex de ganar gastar
string opcionMenuRegex = @"\^[0-4]$";
var juego = Juego.GetInstancia();
MostrarMenu();
var opc = ProcesarOpcion();
switch (opc)
{
  case 0: break;
  case 1:
    var entradaProcesada = juego.ProcesarEntrada(); juego.GanarExp(entradaProcesada.Item1, entradaProcesada.Item2);
    break;
  case 2:  var entradaProcesada2 = juego.ProcesarEntrada(); juego.GastarExp(entradaProcesada2.Item1, entradaProcesada2.Item2);
    break;
  case 3:
    var entradaProcesada3 = juego.ProcesarEntradaRegalar();  juego.RegalarXp(entradaProcesada3.Item1, entradaProcesada3.Item2, entradaProcesada3.Item3);
    break;
  case 4: juego.ListarPersonajes();
    break;
} 
return;

void MostrarMenu(){
Console.WriteLine("Bienvenido elige 1 opcion de 0 a 4");
Console.WriteLine("1 Ganar XP");
Console.WriteLine("2 Gastar XP ");
Console.WriteLine("3 Regalar XP");
Console.WriteLine("4 Listar Personajes");
Console.WriteLine("0 Salir");
}

int ProcesarOpcion()
{
  string input;
  do
  {
    Console.WriteLine("Introduce la opcion de menu");
    input = Console.ReadLine() ?? string.Empty;
  } while (!Regex.IsMatch(input, opcionMenuRegex));
  return int.Parse(input);
}
