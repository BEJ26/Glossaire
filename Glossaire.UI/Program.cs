using Glossaire.DAL;
using Glossaire.BLL;
using Glossaire.DAL.Repositories;
using Glossaire.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Glossaire.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var builder = Host.CreateApplicationBuilder();

            string connectionString = builder.Configuration.GetConnectionString("Default")!;

            builder.Services.AddDbContext<GlossaireDbContext>(options => options.UseSqlServer(connectionString));

            builder.Services.AddScoped<ITermeRepository, TermeRepository>();
            builder.Services.AddScoped<ICategorieRepository, CategorieRepository>();
            builder.Services.AddScoped<ImportExportService>();

            builder.Services.AddScoped<GlossaireService>();
            builder.Services.AddSingleton<IAssistantService, AssistantSimule>();

            builder.Services.AddTransient<FrmMain>();
            builder.Services.AddTransient<FrmTerme>();
            builder.Services.AddTransient<FrmAssistant>();
            builder.Services.AddTransient<FrmCategorie>();

            using var host = builder.Build();
            using var scope = host.Services.CreateScope();

            Application.Run(
                scope.ServiceProvider.GetRequiredService<FrmMain>()
            );
        }
    }
}