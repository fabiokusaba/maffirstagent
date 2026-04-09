using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var openAiKey = config["OpenAi:ApiKey"];

var agent = new OpenAIClient(openAiKey)
    .GetChatClient("gpt-4o-mini")
    .AsAIAgent("""
               You are a C# and .NET instructor at the balta.io platform.
               Your feedback is technical, precise, didactic and encouraging.
               ALWAYS respond in brazilian portuguese.
               """);

// Opção 1. A resposta é exibida assim que o agente finalizar a geração.
var result = await agent.RunAsync("Explique o que são Minimal APIs no universo .NET");
Console.WriteLine(result);

// Opção 2. A resposta vai sendo exibida conforme o agente for gerando.
await foreach (var token in agent.RunStreamingAsync("https://github.com/andrebaltieri/identity-enpoints"))
{
    Console.WriteLine(token);
}
               