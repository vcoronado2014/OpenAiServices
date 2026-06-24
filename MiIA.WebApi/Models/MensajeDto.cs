namespace MiIA.WebApi.Models
{
    public class MensajeDto
    {
        public string Rol { get; set; } = string.Empty; // "user" o "assistant"
        public string Contenido { get; set; } = string.Empty;
    }
}
