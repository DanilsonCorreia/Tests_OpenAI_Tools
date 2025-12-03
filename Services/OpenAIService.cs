using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Linq;
using TestsTools.Models;

namespace TestsTools.Services
{
    public class OpenAIService
    {
        private readonly HttpClient _httpClient;
        private readonly McpService _mcpService;

        public OpenAIService(IConfiguration config, McpService mcpService)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://api.openai.com/v1/")
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", config["OPENAI_API_KEY"]);

            // Importante: este header ativa o formato de resposta novo
            _httpClient.DefaultRequestHeaders.Add("OpenAI-Beta", "response-format=2024-12-01");

            _mcpService = mcpService;
        }

        public async Task<string> AskAsync(string userInput)
        {
            // 1️⃣ Define as ferramentas (tools)
            var tools = new List<object>
            {
                new {
                    type = "function",
                    name = "getWeather",
                    description = "Obtém o clima atual de uma cidade",
                    parameters = new {
                        type = "object",
                        properties = new {
                            lat = new { type = "number" },
                            lon = new { type = "number" }
                        },
                        required = new[] { "lat", "lon" }
                    }
                },
                new {
                    type = "function",
                    name = "getTraffic",
                    description = "Obtém o nível de trânsito em uma coordenada",
                    parameters = new {
                        type = "object",
                        properties = new {
                            lat = new { type = "number" },
                            lon = new { type = "number" }
                        },
                        required = new[] { "lat", "lon" }
                    }
                }
            };

            // 2️⃣ Monta o corpo da requisição inicial
            var requestBody = new
            {
                model = "gpt-4.1-mini",
                input = new object[]
                {
                    new { role = "system", content = "Você é um assistente de turismo inteligente que usa MCPs externos para buscar clima e trânsito."},
                    new { role = "user", content = userInput }
                },
                tools,
                tool_choice = "auto",
            };

            var jsonRequest = JsonConvert.SerializeObject(requestBody);
            var httpContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            // 3️⃣ Envia a requisição inicial
            var httpResponse = await _httpClient.PostAsync("responses", httpContent);
            var jsonResponse = await httpResponse.Content.ReadAsStringAsync();

            if (!httpResponse.IsSuccessStatusCode)
                throw new Exception($"Erro da OpenAI: {httpResponse.StatusCode} - {jsonResponse}");

         var response = JsonConvert.DeserializeObject<OpenAIResponse>(jsonResponse)!;

            // 4️⃣ Verifica se há chamadas de função
            var toolCalls = response.Output?
                .Where(o => o.Type == "function_call")
                .ToList();

            if (toolCalls == null || !toolCalls.Any())
            {
                // Nenhuma tool_call: apenas texto
                var textOutput = response.Output?
                    .FirstOrDefault(o => o.Type == "message")
                    ?.Content?.FirstOrDefault()?.Text;
                Console.WriteLine($"Tokens: {response.Usage.TotalTokens}");
                return textOutput ?? "[sem resposta]";
            }
            Console.WriteLine($"Tokens: {response.Usage.TotalTokens}");
            // 5️⃣ Executa MCPs em paralelo
            var tasks = toolCalls.Select(async call =>
            {
                Console.WriteLine($"🔧 GPT solicitou tool: {call.Name} | args: {call.Arguments}");

                var args = JsonConvert.DeserializeObject<Dictionary<string, object>>(call.Arguments)!;
                var mcpResult = await _mcpService.CallMcpAsync(call.Name, args);

                return new
                {
                   
                    call_id = call.CallId,
                    type = "function_call_output",
                    output = mcpResult.Data 
                };
            });

            var followUpInputs = await Task.WhenAll(tasks);

            // 6️⃣ Envia os resultados MCP de volta ao modelo
            var followUpBody = new
            {
                model = "gpt-4.1-mini",
                previous_response_id = response.Id, // ✅ mantém contexto automaticamente
                input = followUpInputs,
            };

            var followUpJson = JsonConvert.SerializeObject(followUpBody);
            var followUpContent = new StringContent(followUpJson, Encoding.UTF8, "application/json");

            var followUpResponse = await _httpClient.PostAsync("responses", followUpContent);
            var followUpJsonResp = await followUpResponse.Content.ReadAsStringAsync();

            if (!followUpResponse.IsSuccessStatusCode)
                throw new Exception($"Erro ao enviar follow-up: {followUpResponse.StatusCode} - {followUpJsonResp}");

            var followUpParsed = JsonConvert.DeserializeObject<OpenAIResponse>(followUpJsonResp)!;

            var finalText = followUpParsed.Output?
                .FirstOrDefault(o => o.Type == "message")
                ?.Content?.FirstOrDefault()?.Text;
            Console.WriteLine($"Input Tokens: {followUpParsed.Usage.InputTokens}");
            Console.WriteLine($"Output Tokens: {followUpParsed.Usage.OutputTokens}");
            Console.WriteLine($"Tokens: {followUpParsed.Usage.TotalTokens}");
            return finalText ?? "[sem texto gerado após MCP]";
        }
        
    }
}
