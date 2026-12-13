
namespace GestorRefrigeracion.Modelos;

public class Equipo
{
    public int Id { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public string Tipo { get; set; }
    public string NumeroSerie { get; set; }
    public int ClienteId { get; set; }

    public Equipo(string marca, string modelo, string tipo,
                  string numeroSerie, int clienteId)
    {
        Marca = marca;
        Modelo = modelo;
        Tipo = tipo;
        NumeroSerie = numeroSerie;
        ClienteId = clienteId;
    }
}
