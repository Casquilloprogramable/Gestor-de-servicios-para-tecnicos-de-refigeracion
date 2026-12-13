
namespace GestorRefrigeracion.Modelos;

public class Cliente : Persona
{
    public string Direccion { get; set; }

    public Cliente(string nombre, string telefono, string correo, string direccion)
        : base(nombre, telefono, correo)
    {
        Direccion = direccion;
    }

    public override string ObtenerTipoPersona()
    {
        return "Cliente";
    }
}
