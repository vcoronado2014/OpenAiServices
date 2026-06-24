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

            // 1. Configuramos las opciones para obligar al SDK de Azure a usar la API más reciente
            AzureOpenAIClientOptions options = new AzureOpenAIClientOptions();

            // Usamos reflexión para inyectar la versión de API "2024-10-01-preview" que Foundry necesita,
            // evitando errores si el enum local de Visual Studio no está actualizado.
            typeof(AzureOpenAIClientOptions)
                .GetProperty("ServiceVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?
                .SetValue(options, "2024-10-01-preview");

            // 2. Inicialización del cliente oficial apuntando al recurso unificado de Foundry
            AzureOpenAIClient azureClient = new AzureOpenAIClient(new Uri(endpoint), new System.ClientModel.ApiKeyCredential(apiKey), options);

            // 3. Obtenemos el cliente para interacciones de chat usando el deployment de Foundry
            _chatClient = azureClient.GetChatClient(deploymentName);
        }


        // Implementación Simple (Stateless)
        public async Task<string> ResponderConsultaAsincrona(string promptUsuario)
        {
            try
            {
                ChatCompletion completion = await _chatClient.CompleteChatAsync(promptUsuario);
                return completion.Content[0].Text;
            }
            catch (System.ClientModel.ClientResultException ex) when (ex.Status == 429)
            {
                return "En este momento el sistema está experimentando alta demanda. Por favor, intenta de nuevo en unos instantes.";
            }
            catch (System.ClientModel.ClientResultException ex)
            {
                return $"Lo sentimos, ocurrió un problema técnico de conexión con el motor de IA Foundry. (Código: {ex.Status})";
            }
        }

        // Implementación con Historial (Stateful)
        public async Task<string> ResponderConHistorialAsincrona(List<ChatMessage> historialConversacion)
        {
            try
            {
                ChatCompletion completion = await _chatClient.CompleteChatAsync(historialConversacion);
                return completion.Content[0].Text;
            }
            catch (System.ClientModel.ClientResultException ex)
            {
                return $"Error en el servicio de chat Foundry. Detalle: {ex.Message}";
            }
        }
    }
}
