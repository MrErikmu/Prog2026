namespace Banca.Models;


public class Banco
{
    public Banco(CuentaBancaria[] listado)
    {
        Listado = listado;
    }

    public CuentaBancaria[] Listado { get; set; }
    public void ListarCuentas(){}
    private void OrdenarDescendente(){}
    private int BuscarCuentaById(){}
    
    
}