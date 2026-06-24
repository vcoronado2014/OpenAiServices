namespace MiIA.WebApi.Models
{
    public class MensajeDto
    {
        // El rol define el origen: "user" (el alumno/cliente) o "assistant" (la respuesta previa guardada en la interfaz)
        public string Rol { get; set; } = string.Empty;
        public string Contenido { get; set; } = string.Empty;
    }
}
