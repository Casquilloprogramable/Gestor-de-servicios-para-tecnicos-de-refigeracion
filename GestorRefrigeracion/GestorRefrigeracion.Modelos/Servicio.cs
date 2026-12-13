
namespace GestorRefrigeracion.Modelos;

public class Servicio
{
    public int Id { get; set; }
    public int EquipoId { get; set; }
    public int TecnicoId { get; set; }
    public string Diagnostico { get; set; }
    public string Descripcion { get; set; }
    public decimal Costo { get; set; }
    public string Estado { get; set; }
    public DateTime Fecha { get; set; }

    public Servicio(int equipoId, int tecnicoId,
                    string diagnostico, string descripcion,
                    decimal costo)
    {
        EquipoId = equipoId;
        TecnicoId = tecnicoId;
        Diagnostico = diagnostico;
        Descripcion = descripcion;
        Costo = costo;
        Estado = "Pendiente";
        Fecha = DateTime.Now;
    }

    // Sobrecarga 1: costo básico
    public decimal CalcularCosto()
    {
        return Costo;
    }

    // Sobrecarga 2: costo con materiales
    public decimal CalcularCosto(decimal costoMateriales)
    {
        return Costo + costoMateriales;
    }

    // Sobrecarga 3: costo con materiales y descuento
    public decimal CalcularCosto(decimal costoMateriales,
                                decimal descuentoPorcentaje)
    {
        decimal subtotal = Costo + costoMateriales;
        return subtotal - (subtotal * descuentoPorcentaje / 100);
    }
}
