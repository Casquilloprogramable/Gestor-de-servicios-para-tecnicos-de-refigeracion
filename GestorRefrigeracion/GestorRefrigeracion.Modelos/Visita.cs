
namespace GestorRefrigeracion.Modelos;

public class Visita
{
    public int Id { get; set; }
    public int ServicioId { get; set; }
    public DateTime Fecha { get; set; }
    public string Observaciones { get; set; }
    public string Resultado { get; set; }

    public Visita(int servicioId, DateTime fecha,
                  string observaciones, string resultado)
    {
        ServicioId = servicioId;
        Fecha = fecha;
        Observaciones = observaciones;
        Resultado = resultado;
    }
}
