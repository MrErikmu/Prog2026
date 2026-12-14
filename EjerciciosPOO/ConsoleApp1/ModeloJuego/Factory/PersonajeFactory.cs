using ConsoleApp1.Models;

namespace ConsoleApp1.Factory;

public static class PersonajeFactory
{
     /// <summary>
     /// Metodo de clase para sembrar de datos a la clase Juego
     /// </summary>
     /// <returns>Array con 5 objetos Personaje de prueba </returns>
     public static Personaje[]Seed()
     {
          var p1 = new Personaje()
          {
               Clave = "MA01",
               Nombre = "Marta",
               Subscripcion = Status.Plus,
               Xp = 1.250m
          };
          var p2 = new Personaje()
          {
               Clave = "DI02",
               Nombre = "Diego",
               Subscripcion = Status.Normal,
               Xp = 980m
          };
          var p3 = new Personaje()
          {
               Clave = "LU03",
               Nombre = "Lucia",
               Subscripcion = Status.Plus,
               Xp = 1.430m
          };
          var p4 = new Personaje()
          {
               Clave = "OM04",
               Nombre = "Omar",
               Subscripcion = Status.Normal,
               Xp = 750m
          };
          var p5 = new Personaje()
          {
               Clave = "NO05",
               Nombre = "Nora",
               Subscripcion = Status.Normal,
               Xp = 300m
          };
          Personaje[] listado = [p1, p2, p3, p4, p4];
          return listado;
     }
}