
namespace GestorRefrigeracion.Modelos;

public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public string Correo { get; set; }

    // Constructor
    protected Persona(string nombre, string telefono, string correo)
    {
        Nombre = nombre;
        Telefono = telefono;
        Correo = correo;
    }

    // Método abstracto
    public abstract string ObtenerTipoPersona();
}
