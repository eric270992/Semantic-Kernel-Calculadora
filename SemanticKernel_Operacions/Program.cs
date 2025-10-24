using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.SemanticKernel;
using SemanticKernel_Operacions.PLUGINS;
using SemanticKernel_Operacions.SERVICES;

namespace SemanticKernel_Operacions
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            var builder = Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    // Afegir configs.json com a font de configuració
                    config.AddJsonFile("configs.json", optional: false, reloadOnChange: true);

                    // Opcional: Afegir variables d'entorn per a sobreescriure, bona pràctica per a secrets
                    config.AddEnvironmentVariables();
                })
                .ConfigureServices((hostContext, services) =>
                {
                    // 1. Registrar els Plugins (Poden ser Singletons)
                    services.AddSingleton<MathPlugin>();

                    // 2. Registrar i Configurar el Kernel de Semantic Kernel

                    // 2.1 Llegir la clau de l'API des de la configuració
                    var configuration = hostContext.Configuration;
                    var geminiApiKey = configuration.GetValue<string>("GeminiSettings:API_KEY");
                    var modelId = configuration.GetValue<string>("GeminiSettings:ModelId") ?? "gemini-2.5-flash"; // Valor per defecte
                    services.AddSingleton(sp =>
                    {
                        var mathPlugin = sp.GetRequiredService<MathPlugin>();

                        var httpClient = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
                        // Construcció del Kernel mitjançant el builder
                        var kernel = Kernel.CreateBuilder()
                            .AddGoogleAIGeminiChatCompletion(
                                modelId: modelId,
                                apiKey: geminiApiKey,
                                httpClient: httpClient
                            )
                            .Build();

                        // Un cop el Kernel està construït, li importem les funcions
                        kernel.ImportPluginFromObject(mathPlugin, "MathFunctions");

                        return kernel;
                    });

                    // 3. Registrar el Servei principal que utilitzarà el Kernel (IHostedService)
                    services.AddHostedService<OrchestrationService>();
                });

            var host = builder.Build();

            Console.WriteLine("Iniciant l'aplicació de consola de Semantic Kernel amb DI...");
            await host.RunAsync();
        }
    }
}
