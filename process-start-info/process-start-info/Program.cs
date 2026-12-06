using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace process_start_info
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IServiceCollection service = new ServiceCollection();
            service.AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build());
            
            IServiceProvider serviceProvider = service.BuildServiceProvider();
            IConfiguration config = serviceProvider.GetRequiredService<IConfiguration>();

            GetSpecificProcess(config);
        }

        static void GetSpecificProcess(IConfiguration config)
        { 
            string? file = config["FilePath"];
            if (File.Exists(file))
            {
                ProcessStartInfo psi = new ProcessStartInfo(file);

                foreach (var verb in psi.Verbs)
                {
                    Console.WriteLine(verb);
                }

                psi.Verb = "Open";
                psi.UseShellExecute = true;
                psi.WindowStyle = ProcessWindowStyle.Minimized;
                Process.Start(psi);
            }
            else
            {
                Console.WriteLine("No file!");
            }
        }
    }
}