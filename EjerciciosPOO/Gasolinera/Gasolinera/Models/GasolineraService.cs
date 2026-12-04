namespace Gasolinera.Models;

public class GasolineraService
{
    private Socio[]_socios { get; }  
    void MostrarCliente(int id);
    void ListarCliente();
    void Repostar();
    //Func auxiliares
    void Ordenar();
    private double PedirCantidad(double litros);
    private decimal CalcularImporte(double litros, decimal precio);
}