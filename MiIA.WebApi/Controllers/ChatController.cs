using MiIA.WebApi.Models;
using MiIA.WebApi.Services;
using Microsoft.AspNetCore.Mvc;
using OpenAI.Chat;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace MiIA.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IAIAssistantService _aiService;
        public ChatController(IAIAssistantService aiService)
        {
            _aiService = aiService;
        }

        // Endpoint 1: Pregunta directa sin memoria (Stateless)
        [HttpPost("preguntar-directo")]
        public async Task<IActionResult> PreguntarIA([FromBody] string mensaje)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
            {
                return BadRequest("El mensaje no puede estar vacío.");
            }

            var respuesta = await _aiService.ResponderConsultaAsincrona(mensaje);
            return Ok(new { respuestaIA = respuesta });
        }

        // Endpoint 2: Conversación fluida con memoria (Stateful)
        [HttpPost("conversar")]
        public async Task<IActionResult> ConversarConIA([FromBody] List<MensajeDto> historialDto)
        {
            if (historialDto == null || !historialDto.Any())
            {
                return BadRequest("El historial de conversación no puede estar vacío.");
            }

            // Reconstruimos el contexto requerido por el SDK moderno
            var listaMensajes = new List<ChatMessage>();

            // Inyectamos un mensaje de sistema inicial para darle la personalidad y restricciones al gpt-4.1-mini
            listaMensajes.Add(new SystemChatMessage("Eres un asistente virtual de soporte técnico corporativo de élite. Sé breve, preciso y profesional."));

            // Mapeamos recursivamente el historial del cliente hacia los tipos nativos del SDK
            foreach (var msg in historialDto)
            {
                if (msg.Rol.ToLower() == "user")
                {
                    listaMensajes.Add(new UserChatMessage(msg.Contenido));
                }
                else if (msg.Rol.ToLower() == "assistant")
                {
                    listaMensajes.Add(new AssistantChatMessage(msg.Contenido));
                }
            }

            // Enviamos todo el bloque contextual acumulado al Wrapper
            var respuestaIA = await _aiService.ResponderConHistorialAsincrona(listaMensajes);

            return Ok(new { respuestaIA = respuestaIA });
        }


    }
}
