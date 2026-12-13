
namespace GestorRefrigeracion.Modelos;

public class Tecnico : Persona
{
    public string Especialidad { get; set; }
    public bool Disponible { get; set; }

    public Tecnico(string nombre, string telefono, string correo,
                   string especialidad)
        : base(nombre, telefono, correo)
    {
        Especialidad = especialidad;
        Disponible = true;
    }

    public override string ObtenerTipoPersona()
    {
        return "Técnico";
    }
}
