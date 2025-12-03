using Microsoft.Extensions.Configuration;
using TestsTools.Services;


var config = new ConfigurationBuilder()
    .AddEnvironmentVariables()
    .AddJsonFile("appsettings.json")
    .Build();

var openAIService = new OpenAIService(config, new McpService(new HttpClient(), config));
while (true)
{
    Console.Write("Você: ");
    var userInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(userInput))
        break;
    
    var response = await openAIService.AskAsync(userInput);
    Console.WriteLine($"Assistente: {response}");
}