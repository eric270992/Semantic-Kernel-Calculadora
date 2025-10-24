using Microsoft.Extensions.Hosting;
using Microsoft.SemanticKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace SemanticKernel_Operacions.SERVICES
{
    public class OrchestrationService : IHostedService
    {
        private readonly Kernel _kernel;
        private readonly IHostApplicationLifetime _appLifetime;

        // Injecció de Dependències: Rep el Kernel ja configurat
        public OrchestrationService(Kernel kernel, IHostApplicationLifetime appLifetime)
        {
            _kernel = kernel;
            _appLifetime = appLifetime;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                await ExecutarOperacio();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error durant l'execució: {ex.Message}");
                Console.ResetColor();
            }
            finally
            {
                // Aturar l'aplicació de consola després de la tasca
                _appLifetime.StopApplication();
            }
        }

        private async Task ExecutarOperacio()
        {
            var prompt = "Calcula el resultat final de 4 + 3 - 2 * 2. Utilitza les teves eines matemàtiques.";

            Console.WriteLine($"\n[SK] Usuari: {prompt}");
            Console.WriteLine("----------------------------------");

            // El Kernel executa la planificació i l'execució de funcions
            var result = await _kernel.InvokePromptAsync(prompt);

            Console.WriteLine("----------------------------------");
            Console.WriteLine($"[SK] Resultat Final: {result}");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("\nEl servei d'orquestració ha finalitzat.");
            return Task.CompletedTask;
        }
    }
}
