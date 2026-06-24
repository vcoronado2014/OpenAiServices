namespace MiIA.WebApi.Services
{
    public interface IAIAssistantService
    {
        Task<string> ResponderConsultaAsincrona(string promptUsuario);
        Task<string> ResponderConHistorialAsincrona(List<OpenAI.Chat.ChatMessage> historialConversacion);
    }
}
