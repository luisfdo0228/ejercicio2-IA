using System.Text;
using System.Text.Json;

namespace Ejercicio2IA.Services;

public class OpenRouterService : IOpenRouterService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OpenRouterService> _logger;

    public OpenRouterService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenRouterService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> AnalyzeRequirements(string requirements)
    {
        try
        {
            var apiKey = _configuration["OpenRouter:ApiKey"];
            var baseUrl = _configuration["OpenRouter:BaseUrl"];

            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("OpenRouter API Key no configurada");
            }

            var prompt = $@"Analiza los siguientes requerimientos de software y genera un JSON estructurado con procesos, subprocesos y casos de uso.

Requerimientos:
{requirements}

IMPORTANTE: Responde ÚNICAMENTE con un objeto JSON válido siguiendo EXACTAMENTE esta estructura (sin texto adicional):

{{
  ""procesos"": [
    {{
      ""nombre"": ""Nombre del proceso"",
      ""descripcion"": ""Descripción del proceso"",
      ""subprocesos"": [
        {{
          ""nombre"": ""Nombre del subproceso"",
          ""descripcion"": ""Descripción del subproceso"",
          ""casos_uso"": [
            {{
              ""nombre"": ""Nombre del caso de uso"",
              ""descripcion"": ""Descripción"",
              ""actor_principal"": ""Actor"",
              ""tipo_caso_uso"": 1,
              ""precondiciones"": ""Precondiciones"",
              ""postcondiciones"": ""Postcondiciones"",
              ""criterios_de_aceptacion"": ""Criterios""
            }}
          ]
        }}
      ]
    }}
  ]
}}

Notas:
- tipo_caso_uso: 1=CRUD, 2=Consulta, 3=Proceso
- Genera entre 1-3 procesos según la complejidad
- Cada proceso debe tener 1-3 subprocesos
- Cada subproceso debe tener 1-5 casos de uso
- Responde SOLO el JSON, sin markdown ni explicaciones";

            var requestBody = new
            {
                model = "deepseek/deepseek-chat",  // Modelo gratuito de OpenRouter
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.3,
                max_tokens = 4000
            };

            var jsonContent = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            _httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "http://localhost:5173");
            _httpClient.DefaultRequestHeaders.Add("X-Title", "Ejercicio2IA");

            var response = await _httpClient.PostAsync($"{baseUrl}/chat/completions", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Error de OpenRouter API: {response.StatusCode} - {errorContent}");
                throw new Exception($"Error al llamar a OpenRouter API: {response.StatusCode}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            _logger.LogInformation($"Respuesta de OpenRouter: {responseContent}");

            using var doc = JsonDocument.Parse(responseContent);
            var aiResponse = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrEmpty(aiResponse))
            {
                throw new Exception("La respuesta de la IA está vacía");
            }

            // Limpiar la respuesta si viene con markdown
            aiResponse = aiResponse.Trim();
            if (aiResponse.StartsWith("```json"))
            {
                aiResponse = aiResponse.Substring(7);
            }
            if (aiResponse.StartsWith("```"))
            {
                aiResponse = aiResponse.Substring(3);
            }
            if (aiResponse.EndsWith("```"))
            {
                aiResponse = aiResponse.Substring(0, aiResponse.Length - 3);
            }

            return aiResponse.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al analizar requerimientos con IA");
            throw;
        }
    }
}
