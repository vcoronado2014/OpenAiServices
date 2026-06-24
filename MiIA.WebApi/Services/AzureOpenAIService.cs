using Azure.AI.OpenAI;
using OpenAI.Chat;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;

namespace MiIA.WebApi.Services
{
    public class AzureOpenAIService : IAIAssistantService
    {
        private readonly ChatClient _chatClient;

        public AzureOpenAIService(IConfiguration configuration)
        {
            string endpoint = configuration["AzureOpenAI:Endpoint"]
                ?? throw new ArgumentNullException("Falta el Endpoint de Azure OpenAI.");
            string apiKey = configuration["AzureOpenAI:ApiKey"]
                ?? throw new ArgumentNullException("Falta la ApiKey de Azure OpenAI.");
            string deploymentName = configuration["AzureOpenAI:DeploymentName"] ?? "gpt-4.1-mini";

            // Inicialización robusta con bypass de versión vía Reflexión para Microsoft Foundry
            AzureOpenAIClientOptions options = new AzureOpenAIClientOptions();
            typeof(AzureOpenAIClientOptions)
                .GetProperty("ServiceVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?
                .SetValue(options, "2024-10-01-preview");

            AzureOpenAIClient azureClient = new AzureOpenAIClient(new Uri(endpoint), new System.ClientModel.ApiKeyCredential(apiKey), options);
            _chatClient = azureClient.GetChatClient(deploymentName);
        }

        // 1. Implementación Simple (Stateless - Una sola pregunta/respuesta)
        public async Task<string> ResponderConsultaAsincrona(string promptUsuario)
        {
            try
            {
                ChatCompletion completion = await _chatClient.CompleteChatAsync(promptUsuario);
                return completion.Content[0].Text;
            }
            catch (System.ClientModel.ClientResultException ex) when (ex.Status == 429)
            {
                // Error específico: Límite de cuota o Rate Limiting superado
                return "En este momento el sistema está experimentando alta demanda. Por favor, intenta de nuevo en unos instantes.";
            }
            catch (System.ClientModel.ClientResultException ex)
            {
                // Errores de comunicación generales del endpoint unificado (ej. 401 Unauthorized, 404 DeploymentNotFound)
                return $"Lo sentimos, ocurrió un problema técnico con el motor de IA Foundry. (Código de estado: {ex.Status})";
            }
            catch (TimeoutException)
            {
                return "La solicitud ha tardado demasiado tiempo en responder. Inténtalo nuevamente.";
            }
        }

        // 2. Implementación con Historial (Stateful - Mantiene el contexto enviando la lista completa)
        public async Task<string> ResponderConHistorialAsincrona(List<ChatMessage> historialConversacion)
        {
            try
            {
                // Le enviamos al SDK la lista completa estructurada de mensajes (System, User, Assistant)
                ChatCompletion completion = await _chatClient.CompleteChatAsync(historialConversacion);
                return completion.Content[0].Text;
            }
            catch (System.ClientModel.ClientResultException ex) when (ex.Status == 429)
            {
                return "Límite de peticiones excedido en el chat. Espera un momento antes de continuar la conversación.";
            }
            catch (System.ClientModel.ClientResultException ex)
            {
                return $"Error en el servicio de chat Foundry. Detalle: {ex.Message}";
            }
        }
    }

}
